using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    internal enum ObservationOutcome
    {
        NoAttempt,
        ReportReceived,
        NoNewReport,
        ContactRestored
    }

    internal sealed class ObservationExercise
    {
        internal const float ObservationRange = 20f;
        private const float CooldownSeconds = 3f;
        private const float ExpirationSeconds = 5f;
        private const float BaseRadius = 3.5f;
        private const float GridSize = 4f;
        private const float TargetSpeed = 1.5f;
        private const float RouteLegLength = 20f;
        private static readonly Vector3[] Route =
        {
            new Vector3(-12f, 0f, 14f),
            new Vector3(8f, 0f, 14f),
            new Vector3(8f, 0f, 34f),
            new Vector3(-12f, 0f, 34f)
        };

        private readonly Vector3 origin;
        private Vector3 lastCenter;
        private float lastReportTime;
        private float? lastRequestTime;
        internal int ReportCount { get; private set; }
        internal ObservationOutcome LastOutcome { get; private set; }
        internal float? LostAt { get; private set; }
        internal float? RecoverySeconds { get; private set; }

        internal ObservationExercise(Vector3 origin)
        {
            this.origin = origin;
        }

        internal Vector3 TargetPositionAt(float trainingTime)
        {
            float routeProgress = Mathf.Repeat(trainingTime * TargetSpeed / RouteLegLength, Route.Length);
            int leg = Mathf.FloorToInt(routeProgress);
            Vector3 offset = Vector3.Lerp(Route[leg], Route[(leg + 1) % Route.Length], routeProgress - leg);
            return origin + offset;
        }

        internal float SecondsUntilReady(float trainingTime)
        {
            return lastRequestTime.HasValue ? Mathf.Max(0f, lastRequestTime.Value + CooldownSeconds - trainingTime) : 0f;
        }

        internal ObservationOutcome RequestReport(float trainingTime, Vector3 boatPosition)
        {
            if (SecondsUntilReady(trainingTime) > 0f)
                return ObservationOutcome.NoAttempt;

            lastRequestTime = trainingTime;
            Vector3 target = TargetPositionAt(trainingTime);
            Vector3 separation = target - boatPosition;
            float horizontalDistanceSquared = separation.x * separation.x + separation.z * separation.z;
            if (horizontalDistanceSquared > ObservationRange * ObservationRange)
            {
                if (ReportCount > 0 && !LostAt.HasValue)
                {
                    LostAt = trainingTime;
                    RecoverySeconds = null;
                }
                LastOutcome = ObservationOutcome.NoNewReport;
                return LastOutcome;
            }

            // The chart receives a grid cell's center, not the target's exact position.
            Vector3 offset = target - origin;
            lastCenter = origin + new Vector3(
                Mathf.Round(offset.x / GridSize) * GridSize,
                0f,
                Mathf.Round(offset.z / GridSize) * GridSize);
            lastReportTime = trainingTime;
            LastOutcome = LostAt.HasValue
                ? ObservationOutcome.ContactRestored
                : ObservationOutcome.ReportReceived;
            if (LostAt is float lossTime)
            {
                RecoverySeconds = trainingTime - lossTime;
                LostAt = null;
            }
            ReportCount++;
            return LastOutcome;
        }

        internal ObservationReport? ReportAt(float trainingTime)
        {
            if (ReportCount == 0)
                return null;

            float age = Mathf.Max(0f, trainingTime - lastReportTime);
            float expansion = Mathf.Clamp(age - ExpirationSeconds, 0f, 10f) * 0.65f;
            return new ObservationReport(lastCenter, BaseRadius + expansion, age, age >= ExpirationSeconds);
        }

        internal void Reset()
        {
            ReportCount = 0;
            lastReportTime = 0f;
            lastRequestTime = null;
            lastCenter = default;
            LastOutcome = ObservationOutcome.NoAttempt;
            LostAt = null;
            RecoverySeconds = null;
        }
    }

    internal readonly struct ObservationReport
    {
        internal Vector3 Center { get; }
        internal float Radius { get; }
        internal float Age { get; }
        internal bool Expired { get; }

        internal ObservationReport(Vector3 center, float radius, float age, bool expired)
        {
            Center = center;
            Radius = radius;
            Age = age;
            Expired = expired;
        }
    }
}
