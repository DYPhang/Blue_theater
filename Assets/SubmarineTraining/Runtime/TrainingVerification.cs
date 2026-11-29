#if SUBMARINE_TRAINING_VERIFICATION
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DriveCommand = BlueTheater.SubmarineTraining.NavigationCourse.DriveCommand;

namespace BlueTheater.SubmarineTraining
{
    internal sealed class TrainingVerification : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartOnRequest()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-submarine-training-smoke-test") >= 0)
                new GameObject("Navigation verification").AddComponent<TrainingVerification>();
        }

        private IEnumerator Start()
        {
            yield return null;
            try
            {
                VerifyCourse();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Application.Quit(1);
                yield break;
            }

            Debug.Log("[Navigation check] ALL PASSED");
            Application.Quit(0);
        }

        private static void VerifyCourse()
        {
            var helm = FindAnyObjectByType<NavigationHelm>();
            var exercise = FindAnyObjectByType<NavigationCourse>();
            Require(helm != null && exercise != null && SceneManager.GetActiveScene().name == "SubmarineTraining", "Player opens the navigation scene");
            helm.RunInRealTime = false;
            Vector3 origin = exercise.Boat.transform.position;
            Require(!helm.Outside && helm.CabinView.isActiveAndEnabled && !helm.OutsideView.isActiveAndEnabled, "Only the cabin camera is active on launch");
            Require(!exercise.Moving && !exercise.Arrived && Close(exercise.Heading, 0f), "Boat starts stopped and pointing at 000 degrees");
            Require(Close(exercise.TargetOffset, 30f) && Close(exercise.DistanceToRing, 19f), "Target starts at 30 degrees right with 19 metres to the rim");

            exercise.RequestTurn(-1);
            Require(Close(exercise.Heading, 0f) && Close(exercise.RequestedHeading, 345f) && exercise.Turning,
                "A turn input sets the requested heading without snapping the boat");
            exercise.Advance(0.25f);
            Require(Close(exercise.Heading, 352.5f) && exercise.Boat.transform.position == origin,
                "The stopped boat passes through the midpoint of a left turn");
            exercise.Advance(0.25f);
            Require(Close(exercise.Heading, 345f) && Close(exercise.TargetOffset, 45f) && exercise.Boat.transform.position == origin,
                "Left changes heading by 15 degrees in place and handles the 000-degree wrap");
            exercise.RequestTurn(1);
            exercise.Advance(0.75f);
            Require(Close(exercise.Heading, 0f) && Close(exercise.TargetOffset, 30f) && !exercise.Turning,
                "Right restores the start heading across the wrap without overshooting");

            exercise.SetDrive(DriveCommand.Forward);
            exercise.Advance(2f);
            Require(!exercise.Arrived && Mathf.Abs(exercise.TargetOffset) > 30f, "Sailing straight from the wrong heading increases the correction");
            exercise.RequestTurn(1);
            Vector3 beforeTurn = exercise.Boat.transform.position;
            exercise.Advance(0.25f);
            Vector3 firstHalf = exercise.Boat.transform.position - beforeTurn;
            Require(exercise.Moving && Close(exercise.Heading, 7.5f) && firstHalf.x > 0.04f && firstHalf.z > 0.7f,
                "The moving boat steers along a curve and keeps its forward command");
            helm.ToggleView();
            Require(helm.Outside && exercise.Turning && Close(exercise.Heading, 7.5f) && Close(exercise.RequestedHeading, 15f),
                "Switching views mid-turn preserves the current and requested headings");
            exercise.Advance(0.25f);
            Vector3 secondHalf = exercise.Boat.transform.position - beforeTurn - firstHalf;
            Require(Close(exercise.Heading, 15f) && !exercise.Turning && secondHalf.x > firstHalf.x,
                "The turn continues in the outside view and the track bends progressively");
            exercise.RequestTurn(-1);
            helm.ResetExercise();
            exercise.Advance(1f);
            Require(!exercise.Moving && !exercise.Turning && !helm.Outside && Close(exercise.Heading, 0f)
                && exercise.Boat.transform.position == origin, "Reset clears pending turn commands and motion");

            exercise.RequestTurn(1);
            exercise.RequestTurn(1);
            exercise.Advance(0.5f);
            Require(Close(exercise.Heading, 15f) && Close(exercise.RequestedHeading, 30f) && exercise.Turning,
                "Two quick right clicks add up without snapping to 030 degrees");
            exercise.Advance(0.5f);
            Require(Close(exercise.TargetOffset, 0f) && !exercise.Turning, "Two right clicks put the target ahead");
            exercise.SetDrive(DriveCommand.Forward);
            exercise.Advance(2f);
            float remaining = exercise.DistanceToRing;
            Require(Close(remaining, 13f) && !exercise.Arrived, "Forward moves to within 13 metres of the ring");
            exercise.SetDrive(DriveCommand.Stop);
            exercise.Advance(2f);
            Require(!exercise.Moving && Close(exercise.Speed, 0f) && Close(exercise.DistanceToRing, remaining), "Stop holds position and clears speed");

            exercise.SetDrive(DriveCommand.Forward);
            for (int step = 0; step < 70 && !exercise.Arrived; step++)
                exercise.Advance(0.1f);
            Require(exercise.Arrived && !exercise.Moving && Close(exercise.Speed, 0f) && Close(exercise.DistanceToRing, 0f) && !helm.Outside,
                "The whole course can be completed from the cabin and arrival automatically stops the boat");

            Vector3 finish = exercise.Boat.transform.position;
            int id = exercise.Boat.GetInstanceID();
            exercise.SetDrive(DriveCommand.Reverse);
            exercise.RequestTurn(1);
            exercise.Advance(1f);
            Require(Close(exercise.Heading, 30f) && exercise.Boat.transform.position == finish, "Completed course holds its final position and heading");
            helm.ToggleView();
            Require(helm.Outside && helm.OutsideView.isActiveAndEnabled && !helm.CabinView.isActiveAndEnabled
                && exercise.Arrived && exercise.Boat.GetInstanceID() == id && exercise.Boat.transform.position == finish,
                "Exterior shows the same stopped boat at the goal");
            helm.ResetExercise();
            Require(!helm.Outside && !exercise.Arrived && !exercise.Moving && exercise.Boat.transform.position == origin
                && Close(exercise.Heading, 0f) && Close(exercise.DistanceToRing, 19f), "Reset restores the cabin, boat and target state");

            exercise.RequestTurn(1);
            exercise.RequestTurn(1);
            exercise.Advance(1f);
            exercise.SetDrive(DriveCommand.Forward);
            helm.ToggleView();
            Require(helm.Outside && exercise.Moving && exercise.Boat.GetInstanceID() == id, "Camera switch preserves an active command");
            exercise.Advance(30f);
            Require(exercise.Arrived && !exercise.Moving && Close(Vector3.Distance(origin, exercise.Boat.transform.position), 19f),
                "A large movement step cannot overshoot the ring");

            helm.ResetExercise();
            exercise.SetDrive(DriveCommand.Reverse);
            exercise.Advance(1f);
            Require(exercise.Command == DriveCommand.Reverse && Close(exercise.Speed, 3f)
                && Close(exercise.Heading, 0f) && Close(exercise.Boat.transform.position.z, origin.z - 3f),
                "Reverse moves astern without changing heading");
            helm.ToggleView();
            exercise.SetDrive(DriveCommand.Forward);
            exercise.Advance(1f);
            Require(helm.Outside && exercise.Command == DriveCommand.Forward && Vector3.Distance(exercise.Boat.transform.position, origin) < 0.01f,
                "Forward replaces the reverse command and uses the same boat across views");
            helm.ResetExercise();
            exercise.Boat.TurnBy(210f);
            exercise.SetDrive(DriveCommand.Reverse);
            exercise.Advance(30f);
            Require(exercise.Arrived && exercise.Command == DriveCommand.Stop && Close(exercise.Speed, 0f)
                && Close(exercise.DistanceToRing, 0f), "Entering the ring in reverse stops the boat");

            helm.ResetExercise();
            exercise.RequestTurn(1);
            exercise.RequestTurn(1);
            exercise.SetDrive(DriveCommand.Forward);
            exercise.Advance(6f);
            Require(!exercise.Arrived && exercise.DistanceToRing < 2f && Close(exercise.Heading, 30f),
                "The boat can start moving before a turn finishes");
            exercise.RequestTurn(-1);
            exercise.Advance(0.5f);
            float arrivalHeading = exercise.Heading;
            exercise.Advance(1f);
            Require(exercise.Arrived && !exercise.Turning && arrivalHeading > 15f && arrivalHeading < 30f
                && Close(exercise.Heading, arrivalHeading), "Arrival during a turn stops motion and clears the unfinished turn");

            VerifyHeldSteering(helm, exercise, origin);
        }

        private static void VerifyHeldSteering(NavigationHelm helm, NavigationCourse exercise, Vector3 origin)
        {
            helm.ResetExercise();
            helm.AdvanceSteering(1, 1, 0.1f);
            helm.AdvanceSteering(0, 0, 0.5f);
            Require(Close(exercise.Heading, 15f), "A quick tap still turns exactly one step");

            helm.ResetExercise();
            helm.AdvanceSteering(1, 1, 0.1f);
            for (int step = 0; step < 19; step++)
                helm.AdvanceSteering(0, 1, 0.1f);
            Require(Close(exercise.Heading, 60f) && exercise.Boat.transform.position == origin,
                "Holding right continues steering beyond one step");
            helm.AdvanceSteering(0, 0, 1f);
            Require(Close(exercise.Heading, 60f), "Releasing a hold stops turning immediately");

            helm.ResetExercise();
            exercise.SetDrive(DriveCommand.Forward);
            helm.AdvanceSteering(-1, -1, 0.1f);
            helm.ToggleView();
            for (int step = 0; step < 9; step++)
                helm.AdvanceSteering(0, -1, 0.1f);
            Vector3 movement = exercise.Boat.transform.position - origin;
            Require(helm.Outside && exercise.Moving && Close(exercise.Heading, 330f) && movement.x < -0.5f && movement.z > 2.5f,
                "Holding left curves the sailing path through a view switch");
            helm.AdvanceSteering(0, 0, 0.2f);
            Require(Close(exercise.Heading, 330f) && exercise.Moving, "Releasing the helm preserves the forward command");

            helm.ResetExercise();
            helm.AdvanceSteering(1, 1, 0.1f);
            helm.AdvanceSteering(0, 1, 0.2f);
            Require(Close(exercise.Heading, 9f), "Continuous steering can be released before completing a tap-sized turn");
            helm.AdvanceSteering(0, 0, 0.5f);
            Require(Close(exercise.Heading, 9f), "A short hold has no residual turn after release");
        }

        private static bool Close(float actual, float expected)
        {
            return Mathf.Abs(actual - expected) < 0.01f;
        }

        private static void Require(bool condition, string description)
        {
            if (!condition)
                throw new InvalidOperationException(description);
            Debug.Log("[Navigation check] PASS " + description);
        }
    }
}
#endif
