#if SUBMARINE_TRAINING_VERIFICATION
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TelegraphOrder = BlueTheater.SubmarineTraining.NavigationCourse.TelegraphOrder;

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
            if (!RunChecks(VerifyCourse))
                yield break;

            DontDestroyOnLoad(gameObject);
            yield return SceneManager.LoadSceneAsync("SubmarineEvacuation");
            yield return null;
            if (!RunChecks(VerifyEvacuationMission))
                yield break;

            Debug.Log("[Navigation check] ALL PASSED");
            Application.Quit(0);
        }

        private static bool RunChecks(Action verify)
        {
            try
            {
                verify();
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Application.Quit(1);
                return false;
            }
        }

        private static void VerifyCourse()
        {
            var helm = FindAnyObjectByType<NavigationHelm>();
            var exercise = FindAnyObjectByType<NavigationCourse>();
            Require(helm != null && exercise != null && SceneManager.GetActiveScene().name == "SubmarineTraining",
                "Player opens the submarine training scene");
            Require(!exercise.EvacuationEnabled && exercise.MarkerAvailable,
                "The training scene can use the marker without a contact report");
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

            exercise.SetTelegraphOrder(TelegraphOrder.Cruise);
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
            exercise.SetTelegraphOrder(TelegraphOrder.Cruise);
            exercise.Advance(2f);
            float remaining = exercise.DistanceToRing;
            Require(Close(remaining, 16f) && !exercise.Arrived, "Acceleration toward cruise covers three metres in two seconds");
            exercise.SetTelegraphOrder(TelegraphOrder.Stop);
            exercise.Advance(2f);
            Require(!exercise.Moving && Close(exercise.Speed, 0f) && Close(exercise.DistanceToRing, remaining - 2.25f),
                "A stop order coasts 2.25 metres from cruise before coming to rest");

            helm.AdvanceSteering(0, 0, 5f, diveHeld: true);
            Require(Close(exercise.Depth.CurrentDepth, 5f) && !exercise.Arrived,
                "Holding dive to five metres outside the ring does not complete the course");
            exercise.SetTelegraphOrder(TelegraphOrder.Cruise);
            for (int step = 0; step < 70 && !exercise.Arrived; step++)
                exercise.Advance(0.1f);
            Require(exercise.Arrived && !exercise.Moving && Close(exercise.Speed, 0f) && Close(exercise.DistanceToRing, 0f) && !helm.Outside,
                "The whole course can be completed from the cabin and arrival automatically stops the boat");

            Vector3 finish = exercise.Boat.transform.position;
            int id = exercise.Boat.GetInstanceID();
            exercise.SetTelegraphOrder(TelegraphOrder.Reverse);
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
            exercise.Advance(5f, diveHeld: true);
            exercise.SetTelegraphOrder(TelegraphOrder.Cruise);
            helm.ToggleView();
            Require(helm.Outside && exercise.Order == TelegraphOrder.Cruise && Close(exercise.Speed, 0f)
                && exercise.Boat.GetInstanceID() == id, "Camera switch keeps the same boat and an order awaiting acceleration");
            exercise.Advance(30f);
            Vector3 crossing = exercise.Boat.transform.position - origin;
            Require(exercise.Arrived && !exercise.Moving && Close(new Vector2(crossing.x, crossing.z).magnitude, 19f),
                "A large movement step cannot overshoot the ring");

            helm.ResetExercise();
            exercise.SetTelegraphOrder(TelegraphOrder.Reverse);
            exercise.Advance(1f);
            Require(exercise.Order == TelegraphOrder.Reverse && Close(exercise.Speed, -1.5f)
                && Close(exercise.Heading, 0f) && Close(exercise.Boat.transform.position.z, origin.z - 0.75f),
                "Reverse moves astern without changing heading");
            helm.ToggleView();
            exercise.SetTelegraphOrder(TelegraphOrder.Cruise);
            exercise.Advance(2f);
            Require(helm.Outside && exercise.Order == TelegraphOrder.Cruise && Close(exercise.Speed, 1.875f)
                && Close(exercise.Boat.transform.position.z, origin.z - 0.140625f),
                "Forward replaces the reverse command and uses the same boat across views");
            helm.ResetExercise();
            exercise.Boat.TurnBy(210f);
            exercise.Advance(5f, diveHeld: true);
            exercise.SetTelegraphOrder(TelegraphOrder.Reverse);
            exercise.Advance(30f);
            Require(exercise.Arrived && exercise.Order == TelegraphOrder.Stop && Close(exercise.Speed, 0f)
                && Close(exercise.DistanceToRing, 0f), "Entering the ring in reverse stops the boat");

            helm.ResetExercise();
            exercise.Advance(5f, diveHeld: true);
            exercise.RequestTurn(1);
            exercise.RequestTurn(1);
            exercise.SetTelegraphOrder(TelegraphOrder.Cruise);
            exercise.Advance(7f);
            Require(!exercise.Arrived && exercise.DistanceToRing < 2f && Close(exercise.Heading, 30f),
                "The boat can start moving before a turn finishes");
            exercise.RequestTurn(-1);
            exercise.Advance(0.5f);
            float arrivalHeading = exercise.Heading;
            exercise.Advance(1f);
            Require(exercise.Arrived && !exercise.Turning && arrivalHeading > 15f && arrivalHeading < 30f
                && Close(exercise.Heading, arrivalHeading), "Arrival during a turn stops motion and clears the unfinished turn");

            VerifyHeldSteering(helm, exercise, origin);
            VerifyDepth(helm, exercise);
            VerifyMarkerDepth(helm, exercise);
            VerifyChartExercise(helm, exercise);
            VerifyPauseExercise(helm, exercise);
            VerifyObservationExercise(helm, exercise);
            VerifyTelegraphExercise(helm, exercise, origin);
            VerifyRecoveryExercise(helm, exercise);
            VerifyContactRunComparison(helm, exercise);
            VerifyFineSteering(helm, exercise, origin);
            Require(Application.CanStreamedLevelBeLoaded("SubmarineEvacuation"),
                "The verification build contains the separate evacuation scene");
        }

        private static void VerifyEvacuationMission()
        {
            var helm = FindAnyObjectByType<NavigationHelm>();
            var course = FindAnyObjectByType<NavigationCourse>();
            Require(helm != null && course != null && SceneManager.GetActiveScene().name == "SubmarineEvacuation"
                && course.EvacuationEnabled && course.MissionStage == EvacuationStage.FirstReport,
                "The separate evacuation scene starts with the first report objective");
            helm.RunInRealTime = false;
            helm.ResetExercise();
            course.Boat.TurnBy(30f);
            helm.AdvanceSteering(0, 0, 5f, diveHeld: true);
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            helm.AdvanceSteering(0, 0, 8f);
            Require(!course.MarkerAvailable && course.IsAtMarker && Close(course.Depth.CurrentDepth, 5f) && !course.Arrived,
                "Crossing the marker at five metres does not finish the mission before recovering contact");
            helm.AdvanceSteering(0, 0, 3f);
            Require(!course.IsAtMarker && !course.Arrived && course.Moving && course.MissionStage == EvacuationStage.FirstReport,
                "A premature crossing leaves the player free to sail away and collect a report");
            helm.ResetExercise();
            helm.ToggleChart();
            helm.AdvanceSteering(0, 0, 20f);
            Require(helm.RequestObservation() == ObservationOutcome.NoNewReport
                && course.MissionStage == EvacuationStage.FirstReport && !course.MarkerAvailable,
                "A failed request without a prior report does not skip the first objective");

            helm.ResetExercise();
            helm.ToggleChart();
            helm.AdvanceSteering(0, 0, 2f);
            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived
                && course.MissionStage == EvacuationStage.CheckContact && !course.MarkerAvailable,
                "The first report advances the objective to checking for lost contact");
            helm.AdvanceSteering(0, 0, 3f);
            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived
                && course.MissionStage == EvacuationStage.CheckContact,
                "Another successful observation without loss does not unlock the marker");
            helm.AdvanceSteering(0, 0, 15f);
            Require(course.MissionStage == EvacuationStage.CheckContact && helm.Observation.ReportAt(course.ElapsedSeconds).Value.Expired,
                "An old report alone is not a confirmed loss of contact");
            Require(helm.RequestObservation() == ObservationOutcome.NoNewReport
                && course.MissionStage == EvacuationStage.RecoverContact && !course.MarkerAvailable,
                "An out-of-range request after a report starts the recovery objective");
            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 10f);
            Require(helm.RequestObservation() == ObservationOutcome.NoAttempt && Close(course.ElapsedSeconds, 20f)
                && course.MissionStage == EvacuationStage.RecoverContact,
                "Pause freezes the mission clock and prevents observation from moving the objective forward");
            helm.TogglePause();
            course.SetTelegraphOrder(TelegraphOrder.Slow);
            helm.AdvanceSteering(0, 0, 3f);
            Require(helm.RequestObservation() == ObservationOutcome.NoNewReport
                && course.MissionStage == EvacuationStage.RecoverContact, "The player can retry after a failed search");
            course.ShiftTelegraph(1);
            helm.AdvanceSteering(0, 0, 6f);
            Require(helm.RequestObservation() == ObservationOutcome.ContactRestored && course.MarkerAvailable
                && course.MissionStage == EvacuationStage.ReachMarker && !course.Arrived,
                "Sailing back into range and requesting a report unlocks evacuation");
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            helm.AdvanceSteering(0, 0, 2f);
            for (int step = 0; step < 7; step++)
                course.RequestTurn(1);
            helm.AdvanceSteering(0, 0, 3.5f);
            course.SetTelegraphOrder(TelegraphOrder.Slow);
            helm.AdvanceSteering(0, 0, 11f);
            Require(course.IsAtMarker && course.IsTooShallow && !course.Arrived
                && course.MissionStage == EvacuationStage.ReachMarker,
                "The exit remains available after the recovery report ages, but the surface crossing cannot finish");
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            helm.AdvanceSteering(0, 0, 1f);
            helm.AdvanceSteering(0, 0, 3f, diveHeld: true);
            Require(!course.Arrived && course.IsAtMarker && Close(course.Depth.CurrentDepth, 3f),
                "The player can stop inside the marker and adjust depth without failing the mission");
            helm.AdvanceSteering(0, 0, 1f, diveHeld: true);
            Require(course.Arrived && course.MissionStage == EvacuationStage.Complete
                && Close(course.Depth.CurrentDepth, 4f) && !course.Moving,
                "The mission completes at the inclusive four-metre threshold in the exit ring");
            float finishedAt = course.ElapsedSeconds;
            helm.AdvanceSteering(0, 0, 5f, surfaceHeld: true);
            Require(helm.RequestObservation() == ObservationOutcome.NoAttempt && Close(course.ElapsedSeconds, finishedAt)
                && Close(course.Depth.CurrentDepth, 4f), "The completed mission holds its final time and depth");
            helm.ResetExercise();
            Require(course.EvacuationEnabled && course.MissionStage == EvacuationStage.FirstReport
                && !course.MarkerAvailable && !course.Arrived && Close(course.ElapsedSeconds, 0f)
                && !helm.ChartVisible && helm.Observation.ReportCount == 0,
                "Restart resets the mission, relocks the exit and clears previous reports");
        }

        private static void VerifyFineSteering(NavigationHelm helm, NavigationCourse course, Vector3 origin)
        {
            helm.ResetExercise();
            Require(!course.PrecisionSteering && Close(course.TurnStep, 15f), "Training starts in standard steering mode");
            helm.AdvanceSteering(1, 0, 0.1f);
            Require(Close(course.Heading, 3f) && Close(course.RequestedHeading, 15f),
                "A standard tap still queues fifteen degrees at thirty degrees per second");
            helm.TogglePrecisionSteering();
            Require(course.PrecisionSteering && Close(course.TurnStep, 5f) && Close(course.RequestedHeading, 15f),
                "Changing mode preserves a previously requested heading");
            helm.AdvanceSteering(0, 0, 0.25f);
            Require(Close(course.Heading, 6f) && Close(course.RequestedHeading, 15f),
                "The retained heading is now approached at twelve degrees per second");
            helm.AdvanceSteering(0, 0, 0.75f);
            helm.AdvanceSteering(-1, 0, 0.5f);
            Require(Close(course.Heading, 10f) && !course.Turning && course.Boat.transform.position == origin,
                "A fine tap trims the heading by five degrees without position drift when stopped");

            helm.ResetExercise();
            helm.TogglePrecisionSteering();
            helm.AdvanceSteering(-1, -1, 0.1f);
            for (int step = 0; step < 19; ++step)
                helm.AdvanceSteering(0, -1, 0.1f);
            Require(Close(course.Heading, 336f) && !course.Turning, "Holding fine left continues beyond one step and wraps through north");
            helm.TogglePrecisionSteering();
            helm.AdvanceSteering(0, -1, 0.1f);
            Require(Close(course.Heading, 333f) && !course.Turning,
                "Switching during a hold changes the rate without queuing a new step");
            helm.AdvanceSteering(0, 0, 0.5f);
            Require(Close(course.Heading, 333f), "Releasing the steering control holds the achieved heading");

            helm.TogglePrecisionSteering();
            helm.AdvanceSteering(1, 0, 0.1f);
            float beforePause = course.Heading;
            float queued = course.RequestedHeading;
            helm.TogglePause();
            helm.TogglePrecisionSteering();
            helm.AdvanceSteering(0, 0, 3f);
            Require(course.PrecisionSteering && Close(course.Heading, beforePause) && Close(course.RequestedHeading, queued),
                "Pause does not consume the fine turn or accept a mode change");
            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 0.5f);
            Require(Close(course.Heading, queued) && course.PrecisionSteering, "Resuming completes the queued fine step");
            helm.ToggleView();
            helm.TogglePrecisionSteering();
            Require(course.PrecisionSteering, "Changing view leaves the cabin steering setting in effect");
            helm.ResetExercise();
            Require(!course.PrecisionSteering && !course.Turning && Close(course.Heading, 0f), "Restart restores standard steering and a clean heading");

            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(2f);
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            course.Advance(2f);
            course.RequestTurn(1);
            course.RequestTurn(1);
            course.RequestTurn(1);
            course.Advance(1.5f);
            float coarseError = Mathf.Abs(course.TargetOffset);
            helm.TogglePrecisionSteering();
            course.RequestTurn(-1);
            course.Advance(0.5f);
            Require(Close(course.Heading, 40f) && coarseError > 5f && Mathf.Abs(course.TargetOffset) < 2f,
                "A five-degree correction brings the bow closer to the marker than the standard steps");
            helm.AdvanceSteering(0, 0, 5f, diveHeld: true);
            course.SetTelegraphOrder(TelegraphOrder.Slow);
            course.Advance(21f);
            Require(course.Arrived && Close(course.Depth.CurrentDepth, 5f) && !course.Moving,
                "Fine steering lines up a slow-speed pass through the existing depth marker");
            helm.ResetExercise();
        }

        private static void VerifyTelegraphExercise(NavigationHelm helm, NavigationCourse course, Vector3 origin)
        {
            helm.ResetExercise();
            course.ShiftTelegraph(1);
            Require(course.Order == TelegraphOrder.Slow && Close(course.OrderedSpeed, 1f) && Close(course.Speed, 0f),
                "One gear up selects slow ahead without changing the actual speed");
            course.Advance(2f);
            Require(Close(course.Speed, 1f) && Close(course.Boat.transform.position.z, origin.z + 5f / 3f),
                "Slow ahead accelerates and settles at one metre per second");
            course.ShiftTelegraph(1);
            Require(course.Order == TelegraphOrder.Cruise && Close(course.OrderedSpeed, 3f) && Close(course.Speed, 1f),
                "A second gear up orders cruise while the boat still moves at slow speed");
            course.ShiftTelegraph(1);
            course.ShiftTelegraph(1);
            Require(course.Order == TelegraphOrder.Full && Close(course.OrderedSpeed, 5f),
                "The upper end of the telegraph is clamped to full ahead");
            course.Advance(4f);
            Require(Close(course.Speed, 5f), "Actual full speed settles at the five metre per second limit");

            helm.ResetExercise();
            course.ShiftTelegraph(-1);
            course.ShiftTelegraph(-1);
            Require(course.Order == TelegraphOrder.Reverse && Close(course.OrderedSpeed, -1.5f) && !course.Moving,
                "The lower end of the telegraph is clamped to reverse");
            helm.ResetExercise();
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(2f);
            course.SetTelegraphOrder(TelegraphOrder.Reverse);
            Vector3 beforeReverse = course.Boat.transform.position;
            course.Advance(1f);
            Require(Close(course.Speed, 1f) && Close(course.Boat.transform.position.z, beforeReverse.z + 2f),
                "Selecting reverse from cruise first carries the boat forward while slowing");
            course.Advance(0.5f);
            Require(!course.Moving && Close(course.Boat.transform.position.z, beforeReverse.z + 2.25f),
                "A reversing boat reaches zero before starting to travel astern");
            course.Advance(1f);
            Require(Close(course.Speed, -1.5f) && Close(course.Boat.transform.position.z, beforeReverse.z + 1.5f)
                && Close(course.Heading, 0f), "Reverse is slower than cruise and travels behind the bow");

            helm.ResetExercise();
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(2f);
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            helm.AdvanceSteering(0, 0, 0.5f);
            Vector3 coasting = course.Boat.transform.position;
            float coastingTime = course.ElapsedSeconds;
            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 5f);
            Require(course.Boat.transform.position == coasting && Close(course.Speed, 2f)
                && Close(course.ElapsedSeconds, coastingTime) && course.Order == TelegraphOrder.Stop,
                "Pause freezes the current speed and position during a glide to stop");
            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 2f);
            Require(!course.Moving && Close(course.Boat.transform.position.z, coasting.z + 1f),
                "Resuming a stop order runs only the remaining glide");
            helm.ResetExercise();
            Require(course.Order == TelegraphOrder.Stop && !course.Moving && course.Boat.transform.position == origin,
                "Restart resets both the actual speed and the telegraph");

            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(2f);
            course.SetTelegraphOrder(TelegraphOrder.Reverse);
            course.Advance(3f);
            Vector3 singleStep = course.Boat.transform.position;
            helm.ResetExercise();
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            for (int i = 0; i < 20; i++)
                course.Advance(0.1f);
            course.SetTelegraphOrder(TelegraphOrder.Reverse);
            for (int i = 0; i < 30; i++)
                course.Advance(0.1f);
            Require(Vector3.Distance(singleStep, course.Boat.transform.position) < 0.01f && Close(course.Speed, -1.5f),
                "Straight acceleration and reversal cover the same distance with large and small time steps");

            helm.ResetExercise();
            course.Boat.TurnBy(30f);
            course.Advance(5f, diveHeld: true);
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(7f);
            course.SetTelegraphOrder(TelegraphOrder.Reverse);
            course.Advance(10f);
            Require(course.Arrived && !course.Moving && Close(course.DistanceToRing, 0f),
                "The forward glide can enter the ring even when the same tick would later reverse");
            helm.ResetExercise();
            course.Boat.TurnBy(30f);
            course.Advance(5f, diveHeld: true);
            course.SetTelegraphOrder(TelegraphOrder.Slow);
            course.Advance(21f);
            Require(course.Arrived && !course.Moving && Close(course.Depth.CurrentDepth, 5f),
                "Slow ahead can finish the training course at five metres");
        }

        private static void VerifyObservationExercise(NavigationHelm helm, NavigationCourse course)
        {
            helm.ResetExercise();
            ObservationExercise observation = helm.Observation;
            Vector3 initialPosition = observation.TargetPositionAt(0f);
            Vector3 corner = observation.TargetPositionAt(20f / 1.5f);
            Vector3 loop = observation.TargetPositionAt(80f / 1.5f);
            Require(Vector3.Distance(corner - initialPosition, Vector3.right * 20f) < 0.01f
                && Vector3.Distance(loop, initialPosition) < 0.01f, "The contact follows the fixed route and loops");

            helm.AdvanceSteering(0, 0, 2f);
            Require(observation.TargetPositionAt(course.ElapsedSeconds) != initialPosition
                && observation.ReportAt(course.ElapsedSeconds) == null, "The target moves before the first request");
            Require(helm.RequestObservation() == ObservationOutcome.NoAttempt, "Requests need an open cabin chart");
            helm.ToggleChart();
            Require(observation.ReportAt(course.ElapsedSeconds) == null, "Opening the chart does not generate a report");
            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived, "A request produces the first report");
            ObservationReport first = observation.ReportAt(course.ElapsedSeconds).Value;
            Vector3 seenPosition = observation.TargetPositionAt(course.ElapsedSeconds);
            Require(observation.ReportCount == 1 && Close(first.Age, 0f) && !first.Expired
                && seenPosition != first.Center && Vector3.Distance(seenPosition, first.Center) <= first.Radius,
                "Fresh report gives an approximate region that contains the sampled position");
            Require(helm.RequestObservation() == ObservationOutcome.NoAttempt && observation.ReportCount == 1
                && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 3f), "Another request must wait three seconds");

            helm.ToggleView();
            helm.AdvanceSteering(0, 0, 3f);
            Require(helm.RequestObservation() == ObservationOutcome.NoAttempt && observation.ReportCount == 1,
                "Outside view cannot request a report even when the cooldown has elapsed");
            helm.ToggleView();
            helm.ToggleChart();
            helm.AdvanceSteering(0, 0, 4f);
            helm.ToggleChart();
            ObservationReport aged = observation.ReportAt(course.ElapsedSeconds).Value;
            Require(aged.Center == first.Center && aged.Expired && aged.Radius > first.Radius && Close(aged.Age, 7f),
                "Without another request, the contact moves but the old ring stays and grows when the chart is closed");

            var plot = new Rect(14f, 39f, 212f, 129f);
            NavigationChart.Projection projection = helm.Chart.Project(plot, course.Boat.transform.position, course.TargetPosition, aged);
            Vector2 reportCenter = projection.ToScreen(aged.Center);
            Vector2 rim = Vector2.one * (aged.Radius * projection.PixelsPerMetre);
            Require(plot.Contains(reportCenter - rim) && plot.Contains(reportCenter + rim),
                "The chart framing contains the aged uncertainty region");

            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived,
                "An expired report can be replaced by a new request");
            ObservationReport refreshed = observation.ReportAt(course.ElapsedSeconds).Value;
            Require(observation.ReportCount == 2 && refreshed.Center != first.Center && !refreshed.Expired
                && Close(refreshed.Age, 0f) && Close(refreshed.Radius, first.Radius),
                "The next report moves to a new region and restores fresh accuracy");
            Require(Vector3.Distance(observation.TargetPositionAt(course.ElapsedSeconds), refreshed.Center) <= refreshed.Radius,
                "The refreshed region contains the target's new sampled position");
            Vector3 beforePause = observation.TargetPositionAt(course.ElapsedSeconds);

            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 12f);
            Require(helm.RequestObservation() == ObservationOutcome.NoAttempt && observation.ReportCount == 2
                && observation.TargetPositionAt(course.ElapsedSeconds) == beforePause
                && Close(observation.ReportAt(course.ElapsedSeconds).Value.Age, 0f)
                && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 3f),
                "Pause freezes the contact, report age and request cooldown");
            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 3f);
            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived && observation.ReportCount == 3
                && observation.TargetPositionAt(course.ElapsedSeconds) != beforePause,
                "After resuming, another request succeeds at the cooldown boundary");

            helm.ResetExercise();
            Require(!helm.ChartVisible && observation.ReportCount == 0 && observation.ReportAt(course.ElapsedSeconds) == null
                && observation.TargetPositionAt(course.ElapsedSeconds) == initialPosition
                && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 0f), "Restart clears reports, cooldown and patrol progress");
        }

        private static void VerifyRecoveryExercise(NavigationHelm helm, NavigationCourse course)
        {
            helm.ResetExercise();
            helm.ToggleChart();
            ObservationExercise observation = helm.Observation;
            Vector3 origin = course.Boat.transform.position;
            helm.AdvanceSteering(0, 0, 2f);
            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived, "The target starts within observation range");
            ObservationReport first = observation.ReportAt(course.ElapsedSeconds).Value;
            helm.AdvanceSteering(0, 0, 18f);
            Require(Vector3.Distance(origin, observation.TargetPositionAt(course.ElapsedSeconds)) > ObservationExercise.ObservationRange,
                "The target moves out of range while the player is stationary");
            ObservationReport beforeMiss = observation.ReportAt(course.ElapsedSeconds).Value;
            Require(helm.RequestObservation() == ObservationOutcome.NoNewReport
                && observation.LastOutcome == ObservationOutcome.NoNewReport,
                "An eligible out-of-range request returns an explicit no-report outcome");
            ObservationReport afterMiss = observation.ReportAt(course.ElapsedSeconds).Value;
            Require(observation.ReportCount == 1 && afterMiss.Center == first.Center
                && Close(afterMiss.Age, beforeMiss.Age) && Close(afterMiss.Radius, beforeMiss.Radius) && afterMiss.Expired,
                "The failed request leaves the old region, timestamp and report number intact");
            Require(Close(observation.SecondsUntilReady(course.ElapsedSeconds), 3f)
                && helm.RequestObservation() == ObservationOutcome.NoAttempt
                && observation.LastOutcome == ObservationOutcome.NoNewReport,
                "Failure starts the same cooldown and blocked attempts leave feedback intact");

            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 7f);
            Require(Close(observation.ReportAt(course.ElapsedSeconds).Value.Age, afterMiss.Age)
                && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 3f)
                && observation.LostAt is float lostAt && Close(course.ElapsedSeconds - lostAt, 0f),
                "Pause freezes the old report age and the failed request cooldown");
            helm.TogglePause();
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            helm.AdvanceSteering(0, 0, 7f);
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            Require(Close(course.Boat.transform.position.z - origin.z, 18f)
                && observation.LastOutcome == ObservationOutcome.NoNewReport && observation.ReportCount == 1,
                "The player can sail back into range without an automatic report");
            Require(helm.RequestObservation() == ObservationOutcome.ContactRestored
                && observation.LastOutcome == ObservationOutcome.ContactRestored,
                "Requesting from the new position restores contact");
            ObservationReport recovered = observation.ReportAt(course.ElapsedSeconds).Value;
            Require(observation.ReportCount == 2 && recovered.Center != first.Center
                && Close(recovered.Age, 0f) && Close(recovered.Radius, first.Radius) && !recovered.Expired,
                "Reacquisition gives a fresh region and the next report number");

            helm.ResetExercise();
            Require(observation.LastOutcome == ObservationOutcome.NoAttempt && observation.ReportCount == 0
                && observation.LostAt == null && observation.RecoverySeconds == null && Close(helm.RecoveryStoppingDistance, 0f)
                && observation.ReportAt(course.ElapsedSeconds) == null && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 0f),
                "Restart clears report, outcome and request cooldown");
            helm.ToggleChart();
            helm.AdvanceSteering(0, 0, 20f);
            Require(helm.RequestObservation() == ObservationOutcome.NoNewReport
                && observation.ReportAt(course.ElapsedSeconds) == null,
                "A miss before any successful report leaves the chart without a ring");
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            helm.AdvanceSteering(0, 0, 7f);
            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived && observation.ReportCount == 1,
                "The first successful report after a miss is a new contact");

            var boundary = new ObservationExercise(origin);
            Vector3 atRange = boundary.TargetPositionAt(0f) + Vector3.right * ObservationExercise.ObservationRange;
            Require(boundary.RequestReport(0f, atRange - Vector3.up * 8f) == ObservationOutcome.ReportReceived,
                "The range is inclusive and uses horizontal distance");
        }

        private static void VerifyContactRunComparison(NavigationHelm helm, NavigationCourse course)
        {
            float slowTime = RunContactComparison(helm, course, accelerate: false);
            float slowStoppingDistance = helm.RecoveryStoppingDistance;
            float cruiseTime = RunContactComparison(helm, course, accelerate: true);
            float cruiseStoppingDistance = helm.RecoveryStoppingDistance;
            Require(Close(slowTime, 15f) && Close(cruiseTime, 9f),
                "From the same loss and request cadence, shifting up restores contact six seconds sooner");
            Require(Close(slowStoppingDistance, 0.25f) && Close(cruiseStoppingDistance, 2.25f),
                "The faster recovery leaves a longer distance to coast to a stop");

            Vector3 recoveryPosition = course.Boat.transform.position;
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            helm.AdvanceSteering(0, 0, 3f);
            Require(!course.Moving && Close(Vector3.Distance(recoveryPosition, course.Boat.transform.position), cruiseStoppingDistance)
                && Close(course.StoppingDistance, 0f), "The coast estimate matches the actual straight-line stop");
            Require(Close(helm.Observation.RecoverySeconds.Value, cruiseTime)
                && Close(helm.RecoveryStoppingDistance, cruiseStoppingDistance),
                "The completed comparison stays visible after stopping");
        }

        private static float RunContactComparison(NavigationHelm helm, NavigationCourse course, bool accelerate)
        {
            helm.ResetExercise();
            helm.ToggleChart();
            helm.AdvanceSteering(0, 0, 2f);
            Require(helm.RequestObservation() == ObservationOutcome.ReportReceived, "The comparison starts with a valid report");
            helm.AdvanceSteering(0, 0, 18f);
            Require(helm.RequestObservation() == ObservationOutcome.NoNewReport && Close(helm.Observation.LostAt.Value, 20f),
                "A failed request at twenty seconds starts the comparison timer");
            course.SetTelegraphOrder(TelegraphOrder.Slow);
            helm.AdvanceSteering(0, 0, 3f);
            Require(helm.RequestObservation() == ObservationOutcome.NoNewReport && Close(helm.Observation.LostAt.Value, 20f),
                "The first retry fails in both runs and leaves the original timer intact");
            if (accelerate)
                course.ShiftTelegraph(1);

            for (int retry = 0; retry < 5 && !helm.Observation.RecoverySeconds.HasValue; ++retry)
            {
                helm.AdvanceSteering(0, 0, 3f);
                helm.RequestObservation();
            }

            Require(helm.Observation.LastOutcome == ObservationOutcome.ContactRestored
                && helm.Observation.RecoverySeconds.HasValue && helm.Observation.LostAt == null,
                "A successful retry records and freezes the recovery result");
            return helm.Observation.RecoverySeconds.Value;
        }

        private static void VerifyPauseExercise(NavigationHelm helm, NavigationCourse course)
        {
            helm.ResetExercise();
            Vector3 origin = course.Boat.transform.position;
            Require(!helm.IsPaused && Close(course.ElapsedSeconds, 0f), "The exercise starts unpaused at time zero");

            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            helm.AdvanceSteering(1, 1, 0.3f, diveHeld: true);
            helm.ToggleChart();
            Vector3 beforePause = course.Boat.transform.position;
            float heading = course.Heading;
            float depth = course.Depth.CurrentDepth;
            float elapsed = course.ElapsedSeconds;
            Require(depth > 0f && heading > 0f && beforePause.z > origin.z && !course.Turning,
                "The boat is moving, diving and continuously turning before pause");

            helm.TogglePause();
            helm.AdvanceSteering(-1, -1, 2f, surfaceHeld: true);
            helm.AdvanceSteering(0, 0, 3f);
            Require(helm.IsPaused && course.Boat.transform.position == beforePause
                && Close(course.Heading, heading) && Close(course.Depth.CurrentDepth, depth)
                && Close(course.ElapsedSeconds, elapsed) && course.Order == TelegraphOrder.Cruise,
                "Five paused seconds freeze the boat and clock without consuming helm commands");

            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 1f);
            Require(!helm.IsPaused && helm.ChartVisible && course.Order == TelegraphOrder.Cruise
                && Close(course.Speed, 1.95f)
                && Close(course.Boat.transform.position.z, beforePause.z + course.Boat.transform.forward.z * 1.2f),
                "Resume retains the forward command and open chart");
            Require(Close(course.Heading, heading) && Close(course.Depth.CurrentDepth, depth)
                && course.Depth.MovementDirection == 0 && !course.Turning && Close(course.ElapsedSeconds, elapsed + 1f),
                "Releasing the dive and turn while paused leaves no queued motion or elapsed time");

            helm.ResetExercise();
            helm.AdvanceSteering(1, 1, 0.1f);
            helm.TogglePause();
            helm.AdvanceSteering(0, 1, 5f);
            helm.TogglePause();
            helm.AdvanceSteering(0, 1, 0.1f);
            Require(Close(course.Heading, 6f) && Close(course.RequestedHeading, 15f) && course.Turning,
                "Steering held across pause keeps its original step and hold timer");
            helm.AdvanceSteering(0, 1, 0.1f, diveHeld: true);
            Require(Close(course.Heading, 9f) && !course.Turning && course.Depth.CurrentDepth > 0f,
                "Continuing to hold the controls resumes both steering and diving");

            helm.ToggleChart();
            helm.ToggleView();
            helm.TogglePause();
            helm.ResetExercise();
            Require(!helm.IsPaused && !helm.Outside && !helm.ChartVisible && !course.Arrived && !course.Moving
                && !course.Turning && course.Boat.transform.position == origin && Close(course.Heading, 0f)
                && Close(course.Depth.CurrentDepth, 0f) && Close(course.ElapsedSeconds, 0f),
                "Restart from the paused exterior restores the original cabin and zeroes the course");

            helm.AdvanceSteering(1, 0, 0.5f);
            helm.AdvanceSteering(1, 0, 0.5f);
            helm.AdvanceSteering(0, 0, 5f, diveHeld: true);
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            helm.AdvanceSteering(0, 0, 8f);
            Require(course.Arrived && Close(course.Depth.CurrentDepth, 5f), "The restarted exercise still passes at five metres");
            elapsed = course.ElapsedSeconds;
            helm.AdvanceSteering(0, 0, 3f);
            Require(Close(course.ElapsedSeconds, elapsed), "Training time stops after passing the marker");
        }

        private static void VerifyChartExercise(NavigationHelm helm, NavigationCourse course)
        {
            helm.ResetExercise();
            Require(!helm.ChartVisible, "The chart starts closed");
            helm.ToggleChart();
            Require(helm.ChartVisible, "Opening the chart exposes the cabin overlay");

            var plot = new Rect(14f, 42f, 200f, 198f);
            Vector3 origin = course.Boat.transform.position;
            Vector3 marker = course.TargetPosition;
            NavigationChart.Projection initial = helm.Chart.Project(plot, origin, marker);
            Vector2 boatOnChart = initial.ToScreen(origin);
            Vector2 markerOnChart = initial.ToScreen(marker);
            Require(markerOnChart.x > boatOnChart.x && markerOnChart.y < boatOnChart.y,
                "The marker starts northeast of the boat and north projects upward");

            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(3f);
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            course.Advance(2f);
            Vector3 offCourse = course.Boat.transform.position;
            NavigationChart.Projection deviated = helm.Chart.Project(plot, offCourse, marker);
            Vector2 advanced = deviated.ToScreen(offCourse);
            Require(helm.ChartVisible && Close(course.Heading, 0f) && Close(advanced.x, boatOnChart.x)
                && Close(boatOnChart.y - advanced.y, 8.25f * initial.PixelsPerMetre)
                && deviated.ToScreen(marker) == markerOnChart,
                "The chart shows northward travel and the additional glide after the stop order");

            helm.AdvanceSteering(0, 0, 5f, diveHeld: true);
            Vector3 submerged = course.Boat.transform.position;
            Require(Close(course.Depth.CurrentDepth, 5f) && deviated.ToScreen(submerged) == advanced,
                "Diving in place keeps the same two-dimensional chart position");

            helm.ToggleView();
            Require(!helm.ChartVisible && helm.Outside, "The chart hides with the cabin when looking outside");
            helm.ToggleView();
            Require(helm.ChartVisible && !helm.Outside, "Returning to the cabin restores the open chart");
            helm.ToggleChart();
            Require(!helm.ChartVisible && Close(course.Depth.CurrentDepth, 5f), "Closing the chart preserves the boat's depth");
            helm.ToggleChart();

            for (int turn = 0; turn < 3; turn++)
                course.RequestTurn(1);
            course.Advance(1.5f);
            Vector2 heading = deviated.ToScreen(submerged + course.Boat.transform.forward) - advanced;
            Require(Close(course.Heading, 45f) && heading.x > 0f && heading.y < 0f
                && Vector2.Dot(heading.normalized, (markerOnChart - advanced).normalized) > 0.99f,
                "A 45-degree course points the boat northeast toward the plotted marker");
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(7f);
            Require(helm.ChartVisible && course.Arrived && !course.Moving && Close(course.Depth.CurrentDepth, 5f),
                "The corrected course completes the five-metre marker run with the chart open");
            helm.ResetExercise();
            Require(!helm.ChartVisible && course.Boat.transform.position == origin,
                "Restart closes the chart and restores the starting position");

            Vector3 far = origin + new Vector3(200f, 0f, -100f);
            NavigationChart.Projection expanded = helm.Chart.Project(plot, far, marker);
            Require(expanded.PixelsPerMetre < initial.PixelsPerMetre
                && plot.Contains(expanded.ToScreen(far)) && plot.Contains(expanded.ToScreen(marker)),
                "The chart fits both symbols when the boat sails far from the marker");
        }

        private static void VerifyDepth(NavigationHelm helm, NavigationCourse course)
        {
            helm.ResetExercise();
            SubmarineDepth depth = course.Depth;
            Transform marker = helm.DepthReference;
            Vector3 referenceStart = marker.position;
            Vector3 origin = course.Boat.transform.position;
            Require(Close(depth.CurrentDepth, 0f) && depth.MovementDirection == 0 && Close(referenceStart.y, 0f),
                "The boat and fixed waterline start at depth zero");

            depth.Advance(0.1f, true, false);
            Require(Close(depth.CurrentDepth, 0.1f) && depth.MovementDirection == 1,
                "A quick press only moves for the time the dive control was held");
            depth.Advance(2f, false, false);
            Require(Close(depth.CurrentDepth, 0.1f) && depth.MovementDirection == 0,
                "A released quick press does not keep diving");
            for (int frame = 0; frame < 39; frame++)
                depth.Advance(0.1f, true, false);
            Require(Close(depth.CurrentDepth, 4f) && Close(course.Boat.transform.position.y, -4f) && depth.MovementDirection == 1,
                "Holding dive for four seconds moves down four metres");
            depth.Advance(2f, false, false);
            Require(Close(depth.CurrentDepth, 4f) && depth.MovementDirection == 0,
                "Releasing a long dive holds the actual depth");

            helm.ToggleView();
            depth.Advance(1f, false, false);
            Require(helm.Outside && Close(depth.CurrentDepth, 4f) && marker.position == referenceStart,
                "Switching outside preserves the held depth and fixed world reference");
            depth.Advance(2f, false, true);
            Require(Close(depth.CurrentDepth, 2f) && depth.MovementDirection == -1, "Holding surface rises gradually");
            depth.Advance(10f, false, false);
            Require(Close(depth.CurrentDepth, 2f) && depth.MovementDirection == 0, "Releasing surface also holds depth");
            depth.Advance(12f, false, true);
            depth.Advance(1f, false, true);
            Require(Close(depth.CurrentDepth, 0f) && course.Boat.transform.position == origin,
                "Holding surface stops at the waterline without overshooting");
            Require(depth.MovementDirection == 0, "No upward movement remains while holding surface at zero");

            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            for (int step = 0; step < 20; step++)
                helm.AdvanceSteering(0, 0, 0.1f, diveHeld: true);
            Require(Close(course.Boat.transform.position.z, origin.z + 3f) && Close(depth.CurrentDepth, 2f),
                "Forward travel and diving work together on the same boat");
            depth.Advance(2f, true, true);
            Require(Close(depth.CurrentDepth, 2f) && depth.MovementDirection == 0, "Opposing depth inputs keep the current depth");
            depth.Advance(10f, true, false);
            depth.Advance(1f, true, false);
            Require(Close(depth.CurrentDepth, 10f) && Close(course.Boat.transform.position.y, -10f),
                "Sustained dive stops at the ten metre practice limit");
            helm.ResetExercise();
            depth.Advance(1f, false, false);
            Require(!helm.Outside && !course.Moving && course.Boat.transform.position == origin
                && Close(depth.CurrentDepth, 0f) && depth.MovementDirection == 0,
                "Reset clears vertical and horizontal motion and restores the cabin");
        }

        private static void VerifyMarkerDepth(NavigationHelm helm, NavigationCourse course)
        {
            Require(Close(course.MinimumPassDepth, 4f) && Close(course.MaximumPassDepth, 6f),
                "The formal scene uses the four- to six-metre marker band");

            helm.ResetExercise();
            course.Boat.TurnBy(30f);
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(8f);
            Require(course.IsAtMarker && course.IsTooShallow && course.Moving && !course.Arrived,
                "A surface crossing reaches the marker but leaves movement and the objective active");
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            course.Advance(2f);
            Vector3 markerPosition = course.Boat.transform.position;
            helm.AdvanceSteering(0, 0, 3f, diveHeld: true);
            Require(course.IsAtMarker && course.IsTooShallow && !course.Arrived,
                "The stopped boat remains unqualified at three metres in the ring");
            helm.AdvanceSteering(0, 0, 1f, diveHeld: true);
            Require(course.Arrived && !course.Moving && Close(course.Depth.CurrentDepth, 4f)
                && Close(course.Boat.transform.position.x, markerPosition.x) && Close(course.Boat.transform.position.z, markerPosition.z),
                "Adjusting depth while stopped passes at the inclusive four-metre boundary");
            helm.AdvanceSteering(0, 0, 5f, surfaceHeld: true);
            Require(course.Arrived && course.Depth.MovementDirection == 0 && Close(course.Depth.CurrentDepth, 4f),
                "Completed training holds the passing depth until reset");

            helm.ResetExercise();
            Require(!course.Arrived && !course.IsAtMarker && Close(course.Depth.CurrentDepth, 0f),
                "Restart restores the surface and reopens the marker objective");
            course.Boat.TurnBy(30f);
            course.Advance(8f, diveHeld: true);
            course.SetTelegraphOrder(TelegraphOrder.Cruise);
            course.Advance(8f);
            Require(course.IsAtMarker && course.IsTooDeep && course.Moving && !course.Arrived,
                "Entering at eight metres leaves the course active and reports too deep");
            course.SetTelegraphOrder(TelegraphOrder.Stop);
            helm.AdvanceSteering(0, 0, 2f, surfaceHeld: true);
            Require(course.Arrived && Close(course.Depth.CurrentDepth, 6f),
                "Surfacing inside the ring passes at the inclusive six-metre boundary");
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
            exercise.SetTelegraphOrder(TelegraphOrder.Cruise);
            helm.AdvanceSteering(-1, -1, 0.1f);
            helm.ToggleView();
            for (int step = 0; step < 9; step++)
                helm.AdvanceSteering(0, -1, 0.1f);
            Vector3 movement = exercise.Boat.transform.position - origin;
            Require(helm.Outside && exercise.Moving && Close(exercise.Heading, 330f) && movement.x < -0.15f && movement.z > 0.6f,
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
