using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    public sealed class NavigationCourse : MonoBehaviour
    {
        internal enum DriveCommand
        {
            Stop,
            Forward,
            Reverse
        }

        [SerializeField] private SubmarineMotor boat;
        [SerializeField] private LineRenderer targetRing;
        [SerializeField] private Material arrivalMaterial;
        [SerializeField, Range(1f, 45f)] private float turnStep = 15f;
        [SerializeField, Min(1f)] private float turnRate = 30f;
        [SerializeField, Range(0f, SubmarineDepth.DiveDepth)] private float targetDepth = 5f;
        [SerializeField, Range(0f, SubmarineDepth.DiveDepth)] private float depthTolerance = 1f;

        internal const float GoalRadius = 3f;
        private Material startingMaterial;
        private float turnRemaining;

        internal SubmarineMotor Boat => boat;
        internal SubmarineDepth Depth { get; private set; }
        internal DriveCommand Command { get; private set; }
        internal bool Moving => Command != DriveCommand.Stop;
        internal bool Arrived { get; private set; }
        internal float ElapsedSeconds { get; private set; }
        internal float TurnStep => turnStep;
        internal float Speed => Moving ? boat.ForwardSpeed : 0f;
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

        private float TurnRate => Mathf.Max(turnRate, 1f);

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
            if (IsAtMarker && HasPassingDepth)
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
            if (!Arrived && Moving && seconds > turnSeconds)
                AdvanceLeg(seconds - turnSeconds, 0f);
        }

        private void AdvanceLeg(float seconds, float turn)
        {
            if (!Moving)
            {
                boat.TurnBy(turn);
                return;
            }

            Vector3 before = boat.transform.position;
            float direction = Command == DriveCommand.Reverse ? -1f : 1f;
            boat.Advance(direction * Speed * seconds, turn);
            if (HasPassingDepth && TryFindArrival(before, boat.transform.position, out float fraction))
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
            Command = DriveCommand.Stop;
            Depth.Stop();
            Arrived = true;
            targetRing.sharedMaterial = arrivalMaterial;
            Debug.Log($"[Navigation] Passed the depth marker at {Depth.CurrentDepth:0.00} m and stopped.");
        }

        internal void SetDrive(DriveCommand command)
        {
            if (Arrived || command == Command)
                return;

            Command = command;
            Debug.Log($"[Navigation] Drive: {Command}.");
        }

        internal void RequestTurn(int direction)
        {
            if (Arrived)
                return;

            turnRemaining += direction * turnStep;
            Debug.Log($"[Navigation] Requested {(direction < 0 ? "left" : "right")} turn; target heading {RequestedHeading:0.0}.");
        }

        internal void ResetCourse()
        {
            Command = DriveCommand.Stop;
            Arrived = false;
            ElapsedSeconds = 0f;
            turnRemaining = 0f;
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
