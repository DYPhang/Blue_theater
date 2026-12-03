using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    internal enum EvacuationStage
    {
        FirstReport,
        CheckContact,
        RecoverContact,
        ReachMarker,
        Complete
    }

    public sealed class NavigationCourse : MonoBehaviour
    {
        internal enum TelegraphOrder
        {
            Reverse = -1,
            Stop = 0,
            Slow = 1,
            Cruise = 2,
            Full = 3
        }

        [SerializeField] private SubmarineMotor boat;
        [SerializeField] private LineRenderer targetRing;
        [SerializeField] private Material arrivalMaterial;
        [SerializeField] private bool requireContactRecovery;
        [SerializeField, Range(1f, 45f)] private float turnStep = 15f;
        [SerializeField, Min(1f)] private float turnRate = 30f;
        [SerializeField, Range(1f, 15f)] private float precisionTurnStep = 5f;
        [SerializeField, Min(1f)] private float precisionTurnRate = 12f;
        [SerializeField, Range(0f, SubmarineDepth.DiveDepth)] private float targetDepth = 5f;
        [SerializeField, Range(0f, SubmarineDepth.DiveDepth)] private float depthTolerance = 1f;
        [SerializeField, Min(0f)] private float reverseSpeed = 1.5f;
        [SerializeField, Min(0f)] private float slowSpeed = 1f;
        [SerializeField, Min(0f)] private float fullSpeed = 5f;
        [SerializeField, Min(0.1f)] private float acceleration = 1.5f;
        [SerializeField, Min(0.1f)] private float deceleration = 2f;

        internal const float GoalRadius = 3f;
        private Material startingMaterial;
        private float turnRemaining;

        internal SubmarineMotor Boat => boat;
        internal SubmarineDepth Depth { get; private set; }
        internal TelegraphOrder Order { get; private set; }
        internal bool Moving => Speed != 0f;
        internal bool Arrived { get; private set; }
        internal bool EvacuationEnabled => requireContactRecovery;
        internal EvacuationStage MissionStage { get; private set; }
        internal bool MarkerAvailable => !EvacuationEnabled
            || MissionStage == EvacuationStage.ReachMarker || MissionStage == EvacuationStage.Complete;
        internal float ElapsedSeconds { get; private set; }
        internal bool PrecisionSteering { get; private set; }
        internal float TurnStep => PrecisionSteering ? precisionTurnStep : turnStep;
        internal float Speed { get; private set; }
        internal float StoppingDistance => Speed * Speed / (2f * deceleration);
        internal float OrderedSpeed => Order switch
        {
            TelegraphOrder.Reverse => -reverseSpeed,
            TelegraphOrder.Slow => slowSpeed,
            TelegraphOrder.Cruise => boat.ForwardSpeed,
            TelegraphOrder.Full => fullSpeed,
            _ => 0f
        };
        internal float Heading => boat.transform.eulerAngles.y;
        internal bool Turning => turnRemaining != 0f;
        internal float RequestedHeading => Mathf.Repeat(Heading + turnRemaining, 360f);
        internal Vector3 TargetPosition => targetRing.transform.position;
        internal float MinimumPassDepth => Mathf.Max(0f, targetDepth - depthTolerance);
        internal float MaximumPassDepth => Mathf.Min(SubmarineDepth.DiveDepth, targetDepth + depthTolerance);
        internal bool IsAtMarker => (SeaPosition(TargetPosition - boat.transform.position)).sqrMagnitude <= GoalRadius * GoalRadius;
        internal bool IsTooShallow => Depth.CurrentDepth < MinimumPassDepth;
        internal bool IsTooDeep => Depth.CurrentDepth > MaximumPassDepth;

        private bool HasPassingDepth => !IsTooShallow && !IsTooDeep;

        private float TurnRate => Mathf.Max(PrecisionSteering ? precisionTurnRate : turnRate, 1f);

        internal float TargetHeading
        {
            get
            {
                Vector2 offset = SeaPosition(TargetPosition - boat.transform.position);
                return Mathf.Repeat(Mathf.Atan2(offset.x, offset.y) * Mathf.Rad2Deg, 360f);
            }
        }

        internal float TargetOffset => Mathf.DeltaAngle(Heading, TargetHeading);

        internal float DistanceToRing
        {
            get
            {
                float distance = SeaPosition(TargetPosition - boat.transform.position).magnitude;
                return Mathf.Max(0f, distance - GoalRadius);
            }
        }

        private void Awake()
        {
            startingMaterial = targetRing.sharedMaterial;
            Depth = boat.GetComponent<SubmarineDepth>();
        }

        internal void Advance(float seconds, int heldTurn = 0, bool diveHeld = false, bool surfaceHeld = false)
        {
            if (Arrived || seconds <= 0f)
                return;

            ElapsedSeconds += seconds;
            Depth.Advance(seconds, diveHeld, surfaceHeld);
            if (MarkerAvailable && IsAtMarker && HasPassingDepth)
            {
                Complete();
                return;
            }

            float rate = TurnRate;
            if (heldTurn != 0)
            {
                turnRemaining = 0f;
                AdvanceLeg(seconds, heldTurn * rate * seconds);
                return;
            }

            float turn = Mathf.MoveTowards(0f, turnRemaining, rate * seconds);
            float turnSeconds = Mathf.Abs(turn) / rate;
            if (turn != 0f)
            {
                turnRemaining -= turn;
                AdvanceLeg(turnSeconds, turn);
            }

            // The remainder of a frame after aligning follows the new heading.
            if (!Arrived && seconds > turnSeconds)
                AdvanceLeg(seconds - turnSeconds, 0f);
        }

        private void AdvanceLeg(float seconds, float turn)
        {
            float turnRate = turn / seconds;
            while (seconds > 0f && !Arrived)
            {
                float startSpeed = Speed;
                float target = OrderedSpeed;
                // Split a reversal at zero so each travelled segment can be checked for arrival.
                if (startSpeed * target < 0f)
                    target = 0f;
                float rate = Mathf.Abs(target) < Mathf.Abs(startSpeed) ? deceleration : acceleration;
                float timeToTarget = Mathf.Abs(target - startSpeed) / rate;
                float step = startSpeed == target ? seconds : Mathf.Min(seconds, timeToTarget);
                Speed = step >= timeToTarget ? target : Mathf.MoveTowards(startSpeed, target, rate * step);
                float distance = (startSpeed + Speed) * 0.5f * step;
                AdvanceMovement(distance, turnRate * step);
                seconds -= step;
            }
        }

        private void AdvanceMovement(float distance, float turn)
        {
            if (distance == 0f)
            {
                if (turn != 0f)
                    boat.TurnBy(turn);
                return;
            }
            Vector3 before = boat.transform.position;
            boat.Advance(distance, turn);
            if (MarkerAvailable && HasPassingDepth && TryFindArrival(before, boat.transform.position, out float fraction))
            {
                boat.transform.position = Vector3.Lerp(before, boat.transform.position, fraction);
                if (turn != 0f)
                    boat.TurnBy(turn * (fraction - 1f));
                Complete();
            }
        }

        private void Complete()
        {
            turnRemaining = 0f;
            Order = TelegraphOrder.Stop;
            Speed = 0f;
            Depth.Stop();
            Arrived = true;
            if (EvacuationEnabled)
                MissionStage = EvacuationStage.Complete;
            targetRing.sharedMaterial = arrivalMaterial;
            Debug.Log($"[Navigation] Passed the depth marker at {Depth.CurrentDepth:0.00} m and stopped.");
        }

        internal void RecordObservation(ObservationOutcome outcome)
        {
            if (!EvacuationEnabled)
                return;

            MissionStage = (MissionStage, outcome) switch
            {
                (EvacuationStage.FirstReport, ObservationOutcome.ReportReceived) => EvacuationStage.CheckContact,
                (EvacuationStage.CheckContact, ObservationOutcome.NoNewReport) => EvacuationStage.RecoverContact,
                (EvacuationStage.RecoverContact, ObservationOutcome.ContactRestored) => EvacuationStage.ReachMarker,
                _ => MissionStage
            };
        }

        internal void ShiftTelegraph(int step)
        {
            int next = Mathf.Clamp((int)Order + step, (int)TelegraphOrder.Reverse, (int)TelegraphOrder.Full);
            SetTelegraphOrder((TelegraphOrder)next);
        }

        internal void SetTelegraphOrder(TelegraphOrder order)
        {
            if (Arrived || order == Order)
                return;

            Order = order;
            Debug.Log($"[Navigation] Telegraph: {Order}; ordered speed: {OrderedSpeed:0.0} m/s.");
        }

        internal void RequestTurn(int direction)
        {
            if (Arrived)
                return;

            turnRemaining += direction * TurnStep;
            Debug.Log($"[Navigation] Requested {(direction < 0 ? "left" : "right")} turn; target heading {RequestedHeading:0.0}.");
        }

        internal void TogglePrecisionSteering()
        {
            // Keep any queued heading when changing how quickly the boat turns toward it.
            PrecisionSteering = !PrecisionSteering;
        }

        internal void ResetCourse()
        {
            Order = TelegraphOrder.Stop;
            Speed = 0f;
            Arrived = false;
            MissionStage = EvacuationStage.FirstReport;
            ElapsedSeconds = 0f;
            turnRemaining = 0f;
            PrecisionSteering = false;
            boat.ResetPosition();
            Depth.ResetDepth();
            targetRing.sharedMaterial = startingMaterial;
        }

        private bool TryFindArrival(Vector3 before, Vector3 after, out float fraction)
        {
            // Check the travelled segment so a fast boat cannot skip across the ring in one frame.
            Vector2 offset = SeaPosition(before - TargetPosition);
            Vector2 travel = SeaPosition(after - before);
            float squaredRadius = GoalRadius * GoalRadius;
            float outside = offset.sqrMagnitude - squaredRadius;
            fraction = 0f;
            if (outside <= 0f)
                return true;

            float squaredTravel = travel.sqrMagnitude;
            float approach = Vector2.Dot(offset, travel);
            float discriminant = approach * approach - squaredTravel * outside;
            if (squaredTravel <= 0f || approach >= 0f || discriminant < 0f)
                return false;

            fraction = outside / (-approach + Mathf.Sqrt(discriminant));
            return fraction <= 1f;
        }

        private static Vector2 SeaPosition(Vector3 value)
        {
            return new Vector2(value.x, value.z);
        }
    }
}
