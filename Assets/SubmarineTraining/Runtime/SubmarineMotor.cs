using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    public sealed class SubmarineMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float forwardSpeed = 3f;

        private Vector3 startingPosition;
        private Quaternion startingRotation;

        internal float ForwardSpeed => forwardSpeed;

        private void Awake()
        {
            startingPosition = transform.position;
            startingRotation = transform.rotation;
        }

        internal void Advance(float distance, float turnDegrees)
        {
            float halfTurn = turnDegrees * 0.5f;
            float radians = halfTurn * Mathf.Deg2Rad;
            float chordLength = distance;
            if (Mathf.Abs(radians) > 0.00001f)
                chordLength *= Mathf.Sin(radians) / radians;

            // A constant-speed turn follows an arc centred on the midpoint heading.
            Vector3 midpointForward = Quaternion.Euler(0f, halfTurn, 0f) * transform.forward;
            transform.position += midpointForward * chordLength;
            if (turnDegrees != 0f)
                TurnBy(turnDegrees);
        }

        internal void TurnBy(float degrees)
        {
            transform.Rotate(0f, degrees, 0f);
        }

        internal void ResetPosition()
        {
            transform.SetPositionAndRotation(startingPosition, startingRotation);
        }
    }
}
