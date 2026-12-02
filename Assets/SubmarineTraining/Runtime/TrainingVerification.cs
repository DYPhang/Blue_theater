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
            Require(helm != null && exercise != null && SceneManager.GetActiveScene().name == "SubmarineTraining",
                "Player opens the formal submarine training scene");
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

            helm.AdvanceSteering(0, 0, 5f, diveHeld: true);
            Require(Close(exercise.Depth.CurrentDepth, 5f) && !exercise.Arrived,
                "Holding dive to five metres outside the ring does not complete the course");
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
            exercise.Advance(5f, diveHeld: true);
            exercise.SetDrive(DriveCommand.Forward);
            helm.ToggleView();
            Require(helm.Outside && exercise.Moving && exercise.Boat.GetInstanceID() == id, "Camera switch preserves an active command");
            exercise.Advance(30f);
            Vector3 crossing = exercise.Boat.transform.position - origin;
            Require(exercise.Arrived && !exercise.Moving && Close(new Vector2(crossing.x, crossing.z).magnitude, 19f),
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
            exercise.Advance(5f, diveHeld: true);
            exercise.SetDrive(DriveCommand.Reverse);
            exercise.Advance(30f);
            Require(exercise.Arrived && exercise.Command == DriveCommand.Stop && Close(exercise.Speed, 0f)
                && Close(exercise.DistanceToRing, 0f), "Entering the ring in reverse stops the boat");

            helm.ResetExercise();
            exercise.Advance(5f, diveHeld: true);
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
            VerifyDepth(helm, exercise);
            VerifyMarkerDepth(helm, exercise);
            VerifyChartExercise(helm, exercise);
            VerifyPauseExercise(helm, exercise);
            VerifyObservationExercise(helm, exercise);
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
            Require(!helm.RequestObservation(), "Requests need an open cabin chart");
            helm.ToggleChart();
            Require(observation.ReportAt(course.ElapsedSeconds) == null, "Opening the chart does not generate a report");
            Require(helm.RequestObservation(), "A request produces the first report");
            ObservationReport first = observation.ReportAt(course.ElapsedSeconds).Value;
            Vector3 seenPosition = observation.TargetPositionAt(course.ElapsedSeconds);
            Require(observation.ReportCount == 1 && Close(first.Age, 0f) && !first.Expired
                && seenPosition != first.Center && Vector3.Distance(seenPosition, first.Center) <= first.Radius,
                "Fresh report gives an approximate region that contains the sampled position");
            Require(!helm.RequestObservation() && observation.ReportCount == 1
                && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 3f), "Another request must wait three seconds");

            helm.ToggleView();
            helm.AdvanceSteering(0, 0, 3f);
            Require(!helm.RequestObservation() && observation.ReportCount == 1,
                "Outside view cannot request a report even when the cooldown has elapsed");
            helm.ToggleView();
            helm.ToggleChart();
            helm.AdvanceSteering(0, 0, 4f);
            helm.ToggleChart();
            ObservationReport aged = observation.ReportAt(course.ElapsedSeconds).Value;
            Require(aged.Center == first.Center && aged.Expired && aged.Radius > first.Radius && Close(aged.Age, 7f),
                "Without another request, the contact moves but the old ring stays and grows when the chart is closed");

            var plot = new Rect(14f, 40f, 212f, 153f);
            NavigationChart.Projection projection = helm.Chart.Project(plot, course.Boat.transform.position, course.TargetPosition, aged);
            Vector2 reportCenter = projection.ToScreen(aged.Center);
            Vector2 rim = Vector2.one * (aged.Radius * projection.PixelsPerMetre);
            Require(plot.Contains(reportCenter - rim) && plot.Contains(reportCenter + rim),
                "The chart framing contains the aged uncertainty region");

            Require(helm.RequestObservation(), "An expired report can be replaced by a new request");
            ObservationReport refreshed = observation.ReportAt(course.ElapsedSeconds).Value;
            Require(observation.ReportCount == 2 && refreshed.Center != first.Center && !refreshed.Expired
                && Close(refreshed.Age, 0f) && Close(refreshed.Radius, first.Radius),
                "The next report moves to a new region and restores fresh accuracy");
            Require(Vector3.Distance(observation.TargetPositionAt(course.ElapsedSeconds), refreshed.Center) <= refreshed.Radius,
                "The refreshed region contains the target's new sampled position");
            Vector3 beforePause = observation.TargetPositionAt(course.ElapsedSeconds);

            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 12f);
            Require(!helm.RequestObservation() && observation.ReportCount == 2
                && observation.TargetPositionAt(course.ElapsedSeconds) == beforePause
                && Close(observation.ReportAt(course.ElapsedSeconds).Value.Age, 0f)
                && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 3f),
                "Pause freezes the contact, report age and request cooldown");
            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 3f);
            Require(helm.RequestObservation() && observation.ReportCount == 3
                && observation.TargetPositionAt(course.ElapsedSeconds) != beforePause,
                "After resuming, another request succeeds at the cooldown boundary");

            helm.ResetExercise();
            Require(!helm.ChartVisible && observation.ReportCount == 0 && observation.ReportAt(course.ElapsedSeconds) == null
                && observation.TargetPositionAt(course.ElapsedSeconds) == initialPosition
                && Close(observation.SecondsUntilReady(course.ElapsedSeconds), 0f), "Restart clears reports, cooldown and patrol progress");
        }

        private static void VerifyPauseExercise(NavigationHelm helm, NavigationCourse course)
        {
            helm.ResetExercise();
            Vector3 origin = course.Boat.transform.position;
            Require(!helm.IsPaused && Close(course.ElapsedSeconds, 0f), "The exercise starts unpaused at time zero");

            course.SetDrive(DriveCommand.Forward);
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
                && Close(course.ElapsedSeconds, elapsed) && course.Command == DriveCommand.Forward,
                "Five paused seconds freeze the boat and clock without consuming helm commands");

            helm.TogglePause();
            helm.AdvanceSteering(0, 0, 1f);
            Require(!helm.IsPaused && helm.ChartVisible && course.Command == DriveCommand.Forward
                && Close(course.Boat.transform.position.z, beforePause.z + course.Boat.transform.forward.z * 3f),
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
            course.SetDrive(DriveCommand.Forward);
            helm.AdvanceSteering(0, 0, 7f);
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

            course.SetDrive(DriveCommand.Forward);
            course.Advance(3f);
            course.SetDrive(DriveCommand.Stop);
            Vector3 offCourse = course.Boat.transform.position;
            NavigationChart.Projection deviated = helm.Chart.Project(plot, offCourse, marker);
            Vector2 advanced = deviated.ToScreen(offCourse);
            Require(helm.ChartVisible && Close(course.Heading, 0f) && Close(advanced.x, boatOnChart.x)
                && Close(boatOnChart.y - advanced.y, 9f * initial.PixelsPerMetre)
                && deviated.ToScreen(marker) == markerOnChart,
                "Three seconds of intentional northward travel moves the boat arrow nine metres while the marker stays fixed");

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
            course.SetDrive(DriveCommand.Forward);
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

            course.SetDrive(DriveCommand.Forward);
            for (int step = 0; step < 20; step++)
                helm.AdvanceSteering(0, 0, 0.1f, diveHeld: true);
            Require(Close(course.Boat.transform.position.z, origin.z + 6f) && Close(depth.CurrentDepth, 2f),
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
            course.SetDrive(DriveCommand.Forward);
            course.Advance(7f);
            Require(course.IsAtMarker && course.IsTooShallow && course.Moving && !course.Arrived,
                "A surface crossing reaches the marker but leaves movement and the objective active");
            course.SetDrive(DriveCommand.Stop);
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
            course.SetDrive(DriveCommand.Forward);
            course.Advance(7f);
            Require(course.IsAtMarker && course.IsTooDeep && course.Moving && !course.Arrived,
                "Entering at eight metres leaves the course active and reports too deep");
            course.SetDrive(DriveCommand.Stop);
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
