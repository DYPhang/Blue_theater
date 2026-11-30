using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    public sealed class SubmarineDepth : MonoBehaviour
    {
        public const float WaterLevel = 0f;
        public const float DiveDepth = 10f;

        [SerializeField, Min(0.1f)] private float verticalSpeed = 1f;

        internal float CurrentDepth => Mathf.Max(0f, WaterLevel - transform.position.y);
        internal int MovementDirection { get; private set; }

        internal void Advance(float seconds, bool diveHeld, bool surfaceHeld)
        {
            float current = transform.position.y;
            float desiredDepth = (diveHeld ? 1f : 0f) - (surfaceHeld ? 1f : 0f);
            float change = desiredDepth * verticalSpeed * Mathf.Max(seconds, 0f);
            float next = Mathf.Clamp(WaterLevel - current + change, 0f, DiveDepth);
            if (WaterLevel - next != current)
                SetDepth(next);

            int movement = next.CompareTo(WaterLevel - current);
            if (movement != MovementDirection)
            {
                MovementDirection = movement;
                string state = movement > 0 ? "Diving" : movement < 0 ? "Surfacing" : "Holding";
                Debug.Log($"[Depth] {state} at {next:0.00} m.");
            }
        }

        internal void ResetDepth()
        {
            Stop();
            SetDepth(0f);
        }

        internal void Stop()
        {
            MovementDirection = 0;
        }

        private void SetDepth(float metres)
        {
            Vector3 position = transform.position;
            position.y = WaterLevel - metres;
            transform.position = position;
        }
    }
}
