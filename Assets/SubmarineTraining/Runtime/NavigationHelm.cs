using UnityEngine;
using TelegraphOrder = BlueTheater.SubmarineTraining.NavigationCourse.TelegraphOrder;

namespace BlueTheater.SubmarineTraining
{
    public sealed class NavigationHelm : MonoBehaviour
    {
        [SerializeField] private NavigationCourse exercise;
        [SerializeField] private Camera cabinView;
        [SerializeField] private Camera outsideView;
        [SerializeField] private Transform depthReference;

        private static readonly Vector3 OutsideOffset = new Vector3(-15f, 1.4f, -16f);
        private static readonly float[] DepthReferenceMarks = { 0f, 5f, 10f };
        private static readonly Color Accent = new Color(0.50f, 0.99f, 0.84f);
        private static readonly Color Gold = new Color(1f, 0.78f, 0.48f);
        private const float HoldToSteerSeconds = 0.25f;

        private Font interfaceFont;
        private bool chinese;
        private GUIStyle heading;
        private GUIStyle label;
        private GUIStyle centerLabel;
        private GUIStyle status;
        private GUIStyle depthNumber;
        private GUIStyle depthButton;
        private GUIStyle steeringButton;
        private GUIStyle forwardButton;
        private GUIStyle stopButton;
        private GUIStyle gearButton;
        private GUIStyle selectedGearButton;
        private GUIStyle turnModeButton;
        private GUIStyle precisionModeButton;
        private Texture2D[] buttonTextures;
        private int mouseTurn;
        private int mouseDepth;
        private int lastHeldTurn;
        private float heldTurnSeconds;
        private bool chartOpen;

        internal bool Outside { get; private set; }
        internal Camera CabinView => cabinView;
        internal Camera OutsideView => outsideView;
        internal Transform DepthReference => depthReference;
        internal bool RunInRealTime { get; set; } = true;
        internal NavigationChart Chart { get; private set; }
        internal ObservationExercise Observation { get; private set; }
        internal float RecoveryStoppingDistance { get; private set; }
        internal bool ChartVisible => chartOpen && !Outside;
        internal bool IsPaused { get; private set; }

        private void Start()
        {
            Vector3 origin = exercise.Boat.transform.position;
            Chart = new NavigationChart(origin);
            Observation = new ObservationExercise(origin);
            SetView(false);
            FollowBoat();
            Debug.Log("[Navigation] Ready at the helm.");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetExercise();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
                return;
            }

            if (IsPaused)
                return;

            if (Input.GetKeyDown(KeyCode.Tab))
                ToggleView();
            if (!Outside && Input.GetKeyDown(KeyCode.M))
                ToggleChart();
            if (Input.GetKeyDown(KeyCode.F))
                RequestObservation();
            if (Input.GetKeyDown(KeyCode.T))
                TogglePrecisionSteering();

            ReadHelmKeys();

            if (RunInRealTime)
            {
                int mouseTurnPressed = ReadMouseControls();
                ReadSteering(Time.deltaTime, mouseTurnPressed);
            }
        }

        private void ReadHelmKeys()
        {
            bool increase = Pressed(KeyCode.W, KeyCode.UpArrow);
            bool decrease = Pressed(KeyCode.S, KeyCode.DownArrow);
            if (Input.GetKeyDown(KeyCode.Space) || (increase && decrease))
                exercise.SetTelegraphOrder(TelegraphOrder.Stop);
            else if (increase)
                exercise.ShiftTelegraph(1);
            else if (decrease)
                exercise.ShiftTelegraph(-1);
        }

        private static bool Pressed(KeyCode letter, KeyCode arrow)
        {
            return Input.GetKeyDown(letter) || Input.GetKeyDown(arrow);
        }

        private int ReadMouseControls()
        {
            int turnPressed = 0;
            if (!Outside && Input.GetMouseButtonDown(0))
            {
                float scale = InterfaceScale;
                float width = Screen.width / scale;
                float height = Screen.height / scale;
                Vector3 pointer = Input.mousePosition;
                Vector2 position = new Vector2(pointer.x / scale, (Screen.height - pointer.y) / scale);
                if (SteeringButton(width, height, 0).Contains(position))
                    turnPressed = -1;
                else if (SteeringButton(width, height, 1).Contains(position))
                    turnPressed = 1;
                mouseTurn = turnPressed;

                if (DepthButton(width, height, 0).Contains(position))
                    mouseDepth = 1;
                else if (DepthButton(width, height, 1).Contains(position))
                    mouseDepth = -1;
                else
                    mouseDepth = 0;
            }

            if (Outside || !Input.GetMouseButton(0))
            {
                mouseTurn = 0;
                mouseDepth = 0;
            }

            return turnPressed;
        }

        private void ReadSteering(float seconds, int mousePressed)
        {
            bool leftHeld = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || mouseTurn == -1;
            bool rightHeld = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || mouseTurn == 1;
            bool leftPressed = Pressed(KeyCode.A, KeyCode.LeftArrow) || mousePressed == -1;
            bool rightPressed = Pressed(KeyCode.D, KeyCode.RightArrow) || mousePressed == 1;
            int held = TurnDirection(leftHeld, rightHeld);
            int tapped = TurnDirection(leftHeld || leftPressed, rightHeld || rightPressed);
            int pressed = (leftPressed || rightPressed) ? tapped : 0;
            AdvanceSteering(pressed, held, seconds, Input.GetKey(KeyCode.Q) || mouseDepth == 1,
                Input.GetKey(KeyCode.E) || mouseDepth == -1);
        }

        internal void AdvanceSteering(int pressedTurn, int heldTurn, float seconds, bool diveHeld = false, bool surfaceHeld = false)
        {
            if (IsPaused)
                return;

            if (pressedTurn == 0 && heldTurn != lastHeldTurn)
                pressedTurn = heldTurn;
            if (pressedTurn != 0)
                exercise.RequestTurn(pressedTurn);

            if (pressedTurn != 0 || heldTurn != lastHeldTurn)
            {
                heldTurnSeconds = 0f;
                lastHeldTurn = heldTurn;
            }

            if (heldTurn != 0)
                heldTurnSeconds += seconds;

            // A tap completes one step. A hold steers at the same rate until release.
            int continuousTurn = heldTurnSeconds >= HoldToSteerSeconds ? heldTurn : 0;
            exercise.Advance(seconds, continuousTurn, diveHeld, surfaceHeld);
        }

        private static int TurnDirection(bool left, bool right)
        {
            return (right ? 1 : 0) - (left ? 1 : 0);
        }

        internal void ToggleView()
        {
            SetView(!Outside);
            Debug.Log(Outside ? "[Navigation] Outside view." : "[Navigation] Cabin view.");
        }

        internal void ToggleChart()
        {
            chartOpen = !chartOpen;
            Debug.Log(chartOpen ? "[Chart] Open." : "[Chart] Closed.");
        }

        internal ObservationOutcome RequestObservation()
        {
            if (IsPaused || exercise.Arrived || !ChartVisible)
                return ObservationOutcome.NoAttempt;

            ObservationOutcome outcome = Observation.RequestReport(exercise.ElapsedSeconds, exercise.Boat.transform.position);
            exercise.RecordObservation(outcome);
            if (outcome == ObservationOutcome.ContactRestored)
                RecoveryStoppingDistance = exercise.StoppingDistance;
            if (outcome != ObservationOutcome.NoAttempt)
                Debug.Log($"[Chart] Observation: {outcome}; reports: {Observation.ReportCount}.");
            return outcome;
        }

        internal void TogglePause()
        {
            IsPaused = !IsPaused;
            // A new mouse press is required after using the menu.
            mouseTurn = 0;
            mouseDepth = 0;
            Debug.Log(IsPaused ? "[Navigation] Paused." : "[Navigation] Resumed.");
        }

        internal void TogglePrecisionSteering()
        {
            if (!IsPaused && !Outside && !exercise.Arrived)
                exercise.TogglePrecisionSteering();
        }

        internal void ResetExercise()
        {
            IsPaused = false;
            exercise.ResetCourse();
            Observation.Reset();
            RecoveryStoppingDistance = 0f;
            chartOpen = false;
            ClearHeldControls();
            SetView(false);
            FollowBoat();
            Debug.Log("[Navigation] Reset.");
        }

        private void SetView(bool outside)
        {
            Outside = outside;
            cabinView.gameObject.SetActive(!outside);
            outsideView.gameObject.SetActive(outside);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                ClearHeldControls();
        }

        private void ClearHeldControls()
        {
            mouseTurn = 0;
            mouseDepth = 0;
            lastHeldTurn = 0;
            heldTurnSeconds = 0f;
        }

        private void LateUpdate()
        {
            FollowBoat();
        }

        private void FollowBoat()
        {
            Vector3 position = exercise.Boat.transform.position;
            position.y = SubmarineDepth.WaterLevel;
            outsideView.transform.position = position + OutsideOffset;
            outsideView.transform.LookAt(position + new Vector3(0f, -4.5f, 2f));
        }

        private void OnGUI()
        {
            if (heading == null)
                SetUpStyles();

            float scale = InterfaceScale;
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            DrawStatus();
            DrawDepthReadout(width);
            if (exercise.EvacuationEnabled)
                DrawEvacuationObjective();
            if (!Outside)
            {
                DrawNavigationInstrument(width, height);
                DrawDepthControls(width, height);
                DrawControls(width, height);
                if (ChartVisible)
                {
                    if (!exercise.EvacuationEnabled)
                        DrawRecoveryReadout();
                    DrawChart(width);
                }
            }
            else
                DrawDepthReferenceLabels(scale, width, height);

            const float footerWidth = 720f;
            float footerLeft = (width - footerWidth) / 2f;
            float footerTop = height - 73f;
            DrawPanel(new Rect(footerLeft, footerTop, footerWidth, 56f));
            GUI.Label(new Rect(footerLeft, footerTop + 1f, footerWidth, 28f),
                Text("W / ↑ 加一档     S / ↓ 减一档     A / ← 左转     D / → 右转     空格 停车",
                    "W / ↑ Gear up     S / ↓ Gear down     A / ← Left     D / → Right     Space Stop"), centerLabel);
            string hint = Outside ? Text("Tab  返回舱内", "Tab  Return to helm")
                : Text("Tab  舱外查看    M 海图", "Tab  Outside view    M Chart");
            GUI.Label(new Rect(footerLeft, footerTop + 27f, footerWidth, 28f),
                hint + Text("    R 重来    按住 Q 下潜 / E 上浮    Esc 暂停",
                    "    R Restart    Hold Q / E to dive / surface    Esc Pause"), centerLabel);

            if (IsPaused)
                DrawPauseMenu(width, height);

            GUI.matrix = previous;
        }

        private void DrawPauseMenu(float width, float height)
        {
            DrawColor(new Rect(0f, 0f, width, height), new Color(0f, 0f, 0f, 0.42f));
            const float panelWidth = 360f;
            const float panelHeight = 224f;
            float left = (width - panelWidth) * 0.5f;
            const float top = 46f;
            DrawPanel(new Rect(left, top, panelWidth, panelHeight));
            GUI.Label(new Rect(left + 24f, top + 16f, panelWidth - 48f, 38f),
                Text("训练已暂停", "Training paused"), heading);

            if (GUI.Button(new Rect(left + 24f, top + 71f, panelWidth - 48f, 52f),
                Text("继续", "Resume"), forwardButton))
                TogglePause();

            if (GUI.Button(new Rect(left + 24f, top + 139f, panelWidth - 48f, 52f),
                Text("重开本关", "Restart training"), steeringButton))
                ResetExercise();
        }

        private void DrawChart(float width)
        {
            Rect panel = new Rect(width - 264f, 178f, 240f, 280f);
            DrawPanel(panel);
            float trainingTime = exercise.ElapsedSeconds;
            ObservationReport? latest = Observation.ReportAt(trainingTime);
            var map = new Rect(panel.x + 14f, panel.y + 39f, panel.width - 28f, 129f);
            GUI.Label(new Rect(panel.x, panel.y + 9f, panel.width, 27f),
                Text("↑ 北 · 观测海图", "↑ N · Observation chart"), centerLabel);
            Chart.Draw(map, exercise, latest);

            string message = Text("还没有观测报告", "No observation report");
            if (latest is ObservationReport report)
            {
                int count = Observation.ReportCount;
                int age = Mathf.FloorToInt(report.Age);
                message = report.Expired
                    ? Text($"报告 {count} 已过期 · {age} 秒前", $"Expired #{count} · {age} s ago")
                    : Text($"观测报告 {count} · {age} 秒前", $"Report #{count} · {age} s ago");
            }
            GUI.Label(new Rect(panel.x, map.yMax + 2f, panel.width, 24f), message, centerLabel);

            string outcome = Observation.LastOutcome switch
            {
                ObservationOutcome.NoNewReport => Text("未取得新报告", "No new report"),
                ObservationOutcome.ContactRestored => Text("接触已恢复", "Contact restored"),
                _ => Text($"观测范围 {ObservationExercise.ObservationRange:0} 米",
                    $"Observation range {ObservationExercise.ObservationRange:0} m")
            };
            GUI.Label(new Rect(panel.x, map.yMax + 26f, panel.width, 24f), outcome, centerLabel);

            int wait = Mathf.CeilToInt(Observation.SecondsUntilReady(trainingTime));
            string button = wait > 0
                ? Text($"可再次观测 · {wait} 秒", $"Ready in {wait} s")
                : Text("请求观测  F", "Request report  F");
            bool wasEnabled = GUI.enabled;
            if (exercise.Arrived)
                button = Text("按 R 重开练习", "Press R to restart");
            GUI.enabled = wasEnabled && !IsPaused && !exercise.Arrived && wait == 0;
            if (GUI.Button(new Rect(panel.x + 14f, panel.yMax - 50f, panel.width - 28f, 36f),
                button, steeringButton))
                RequestObservation();
            GUI.enabled = wasEnabled;
        }

        private void DrawRecoveryReadout()
        {
            DrawPanel(new Rect(24f, 178f, 263f, 102f));
            GUI.Label(new Rect(42f, 184f, 225f, 25f), Text("找回接触", "Contact recovery"), status);
            float stopping = exercise.StoppingDistance;
            GUI.Label(new Rect(42f, 211f, 225f, 21f),
                Text($"现在停车约滑行 {stopping:0.00} 米", $"Coast to stop: {stopping:0.00} m"), label);

            if (Observation.RecoverySeconds is float recoveredIn)
            {
                GUI.Label(new Rect(42f, 232f, 225f, 21f),
                    Text($"重获用时 {recoveredIn:0.0} 秒", $"Recovery time: {recoveredIn:0.0} s"), label);
                GUI.Label(new Rect(42f, 253f, 225f, 21f),
                    Text($"重获时停车约滑行 {RecoveryStoppingDistance:0.00} 米",
                        $"Coast at recovery: {RecoveryStoppingDistance:0.00} m"), label);
            }
            else if (Observation.LostAt is float lostAt)
            {
                float elapsed = exercise.ElapsedSeconds - lostAt;
                GUI.Label(new Rect(42f, 232f, 225f, 21f),
                    Text($"找回计时 {elapsed:0.0} 秒", $"Searching: {elapsed:0.0} s"), label);
            }
            else
                GUI.Label(new Rect(42f, 232f, 225f, 21f),
                    Text("取到首份报告后，等一次失联", "Get a report, then lose contact"), label);
        }

        private void DrawEvacuationObjective()
        {
            DrawPanel(new Rect(24f, 178f, 263f, 100f));
            string depthBand = $"{exercise.MinimumPassDepth:0.#}～{exercise.MaximumPassDepth:0.#}";
            (string title, string action, string detail) = exercise.MissionStage switch
            {
                EvacuationStage.FirstReport => (
                    Text("获取首份报告", "Get the first report"),
                    Text("舱内按 M 开图，再按 F", "At the helm, press M, then F"),
                    Text("跟踪目标，再从金色航标撤离", "Track, then exit at the gold ring")),
                EvacuationStage.CheckContact => (
                    Text("检查接触是否丢失", "Check for lost contact"),
                    Text("可在起点等到 00:20 再按 F", "Wait at start to 00:20, then F"),
                    Text("留意「未取得新报告」", "Look for “No new report”")),
                EvacuationStage.RecoverContact => (
                    Text("重新找到目标", "Recover contact"),
                    Text("参考旧蓝圈，向前搜索", "Use the last blue ring"),
                    Text("可以加一档，按 F 再观测", "Change speed and request again")),
                EvacuationStage.ReachMarker => (
                    Text("前往撤离航标", "Head to the exit"),
                    Text($"以 {depthBand} 米深度通过金圈", $"Pass the gold ring at {depthBand} m"),
                    Text("接近时可慢进，按 T 微调", "Use slow ahead and T to line up")),
                _ => (
                    Text("撤离完成", "Evacuation complete"),
                    Text($"通过深度 {exercise.Depth.CurrentDepth:0.0} 米", $"Exit depth {exercise.Depth.CurrentDepth:0.0} m"),
                    Text("按 R 重开本关", "Press R to replay"))
            };
            GUI.Label(new Rect(42f, 184f, 229f, 34f), title, status);
            GUI.Label(new Rect(42f, 219f, 229f, 22f), action, label);
            GUI.Label(new Rect(42f, 242f, 229f, 22f), detail, label);
        }

        private void DrawStatus()
        {
            DrawPanel(new Rect(24f, 22f, 310f, 142f));
            GUI.Label(new Rect(42f, 29f, 278f, 38f),
                Outside ? Text("舱外观察", "Outside view") : Text("舱内驾驶台", "Cabin helm"), heading);
            float speed = exercise.Speed;
            string state;
            if (IsPaused)
                state = Text("已暂停", "Paused");
            else if (exercise.Arrived)
                state = exercise.EvacuationEnabled
                    ? Text("任务完成 · 已停车", "Mission complete · Stopped")
                    : Text("训练完成 · 已停车", "Training complete · Stopped");
            else if (!exercise.Moving)
                state = Text("已停止", "Stopped");
            else if (exercise.Order == TelegraphOrder.Stop)
                state = Text("正在滑行减速", "Coasting to a stop");
            else if (speed * exercise.OrderedSpeed < 0f)
                state = Text("减速后换向", "Slowing before reversing");
            else
                state = speed > 0f ? Text("正在前进", "Moving ahead") : Text("正在倒车", "Moving astern");
            status.normal.textColor = !IsPaused && (exercise.Arrived || exercise.Moving) ? Accent : Gold;
            GUI.Label(new Rect(42f, 69f, 278f, 28f), state, status);
            string order = TelegraphLabel(exercise.Order);
            GUI.Label(new Rect(42f, 99f, 278f, 21f), Text($"车钟 {order}", $"Telegraph {order}"), label);

            float magnitude = Mathf.Abs(speed);
            string reading = speed switch
            {
                > 0f => Text($"实际航速 向前 {magnitude:0.0} 米/秒", $"Actual speed {magnitude:0.0} m/s ahead"),
                < 0f => Text($"实际航速 向后 {magnitude:0.0} 米/秒", $"Actual speed {magnitude:0.0} m/s astern"),
                _ => Text("实际航速 0.0 米/秒", "Actual speed 0.0 m/s")
            };
            if (Outside)
                reading = Text($"航速 {speed:+0.0;-0.0;0.0} 米/秒 · 距圈 {exercise.DistanceToRing:0.0} 米",
                    $"Speed {speed:+0.0;-0.0;0.0} m/s · Ring {exercise.DistanceToRing:0.0} m");
            GUI.Label(new Rect(42f, 119f, 278f, 21f), reading, label);
            int elapsed = Mathf.FloorToInt(exercise.ElapsedSeconds);
            string time = $"{elapsed / 60:00}:{elapsed % 60:00}";
            GUI.Label(new Rect(42f, 139f, 278f, 21f),
                Text($"训练用时 {time}", $"Training time {time}"), label);
        }

        private void DrawDepthReadout(float width)
        {
            const float panelWidth = 315f;
            float left = width - panelWidth - 24f;
            DrawPanel(new Rect(left, 22f, panelWidth, 142f));
            SubmarineDepth depth = exercise.Depth;
            float current = depth.CurrentDepth;
            GUI.Label(new Rect(left + 18f, 31f, 279f, 39f),
                Text($"当前深度  {current:0.0} 米", $"Current depth  {current:0.0} m"), depthNumber);
            string state = Text("深度保持中", "Holding depth");
            if (current <= 0f)
                state = Text("已在水面", "At the surface");
            else if (current >= SubmarineDepth.DiveDepth)
                state = Text("已到练习深度下限", "Depth limit reached");
            else if (depth.MovementDirection > 0)
                state = Text("正在下潜", "Diving");
            else if (depth.MovementDirection < 0)
                state = Text("正在上浮", "Surfacing");
            bool inRange = !exercise.IsTooShallow && !exercise.IsTooDeep;
            if (exercise.Arrived)
                state = Text("航标已通过", "Marker passed");
            else if (exercise.IsAtMarker && !exercise.MarkerAvailable)
                state = Text("航标圈内 · 须先重获接触", "At marker · Recover contact first");
            else if (exercise.IsAtMarker && exercise.IsTooShallow)
                state = Text("航标圈内 · 太浅，继续下潜", "At marker · Too shallow, dive");
            else if (exercise.IsAtMarker && exercise.IsTooDeep)
                state = Text("航标圈内 · 太深，继续上浮", "At marker · Too deep, rise");
            if (IsPaused && !exercise.Arrived)
                state = Text("深度已暂停", "Depth paused");

            Color previous = label.normal.textColor;
            if (exercise.Arrived || inRange)
                label.normal.textColor = Accent;
            else if (exercise.IsAtMarker)
                label.normal.textColor = Gold;
            GUI.Label(new Rect(left + 18f, 80f, 279f, 27f), state, label);
            label.normal.textColor = previous;
            string band = $"{exercise.MinimumPassDepth:0.#}–{exercise.MaximumPassDepth:0.#}";
            GUI.Label(new Rect(left + 18f, 116f, 279f, 26f),
                Text($"过标深度 {band} 米", $"Marker depth {band} m"), label);
        }

        private void DrawDepthControls(float width, float height)
        {
            const float panelWidth = 694f;
            float left = (width - panelWidth) / 2f;
            float top = height - 244f;
            DrawPanel(new Rect(left, top, panelWidth, 65f));
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && !IsPaused && !exercise.Arrived;
            GUI.Button(DepthButton(width, height, 0), Text("按住下潜  Q", "Hold to dive  Q"), depthButton);
            GUI.Button(DepthButton(width, height, 1), Text("按住上浮  E", "Hold to surface  E"), depthButton);
            GUI.enabled = wasEnabled;
        }

        private static Rect DepthButton(float width, float height, int index)
        {
            return new Rect((width - 694f) / 2f + 16f + index * 338f, height - 234f, 324f, 45f);
        }

        private void DrawDepthReferenceLabels(float scale, float width, float height)
        {
            foreach (float mark in DepthReferenceMarks)
            {
                Vector3 world = depthReference.position + new Vector3(0.9f, -mark, 0f);
                Vector3 pixel = outsideView.WorldToScreenPoint(world);
                float x = pixel.x / scale + 9f;
                float y = height - pixel.y / scale - 12f;
                if (pixel.z <= 0f || x < 12f || x + 91f > width - 12f || y < 12f || y > height - 108f)
                    continue;

                string caption = mark == 0f ? Text("水面 0 米", "Surface 0 m") : Text($"{mark:0} 米", $"{mark:0} m");
                DrawPanel(new Rect(x, y, 90f, 26f));
                GUI.Label(new Rect(x, y, 90f, 26f), caption, centerLabel);
            }
        }

        private void DrawNavigationInstrument(float width, float height)
        {
            const float panelWidth = 478f;
            float left = (width - panelWidth) / 2f;
            float top = height * 0.40f;
            float center = width / 2f;
            DrawPanel(new Rect(left, top, panelWidth, 148f));

            string headingReadout = $"{Degrees(exercise.Heading)}°";
            if (exercise.Turning)
                headingReadout += $" → {Degrees(exercise.RequestedHeading)}°";
            string headings = Text($"艇头 {headingReadout}      航标 {Degrees(exercise.TargetHeading)}°",
                $"Heading {headingReadout}      Marker {Degrees(exercise.TargetHeading)}°");
            GUI.Label(new Rect(left, top + 7f, panelWidth, 32f), headings, centerLabel);

            float offset = exercise.TargetOffset;
            const float halfTape = 188f;
            float pointer = center + Mathf.Clamp(offset / 90f, -1f, 1f) * halfTape;
            DrawColor(new Rect(center - halfTape, top + 55f, 2f * halfTape, 2f), new Color(0.25f, 0.43f, 0.48f));
            for (int tick = -2; tick <= 2; tick++)
                DrawColor(new Rect(center + tick * halfTape / 2f - 1f, top + 51f, 2f, 10f), new Color(0.35f, 0.59f, 0.61f));
            DrawColor(new Rect(center - 1.5f, top + 46f, 3f, 20f), Accent);
            if (!exercise.Arrived)
                DrawColor(new Rect(pointer - 4f, top + 43f, 8f, 13f), Gold);

            GUI.Label(new Rect(left + 24f, top + 66f, 80f, 21f), Text("左", "Left"), centerLabel);
            GUI.Label(new Rect(center - 35f, top + 66f, 70f, 21f), Text("正前", "Ahead"), centerLabel);
            GUI.Label(new Rect(left + panelWidth - 104f, top + 66f, 80f, 21f), Text("右", "Right"), centerLabel);

            string guidance = Guidance(offset);
            GUI.Label(new Rect(left, top + 85f, panelWidth, 27f), guidance, centerLabel);

            string step = exercise.TurnStep.ToString("0.#");
            bool precise = exercise.PrecisionSteering;
            string mode = precise
                ? Text($"精细转向 {step}°   T 切换", $"Fine turn {step}°   [T]")
                : Text($"标准转向 {step}°   T 切换", $"Standard turn {step}°   [T]");
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && !IsPaused && !exercise.Arrived;
            if (GUI.Button(new Rect(center - 116f, top + 114f, 232f, 28f), mode,
                precise ? precisionModeButton : turnModeButton))
                TogglePrecisionSteering();
            GUI.enabled = wasEnabled;
        }

        private string Guidance(float offset)
        {
            if (exercise.Arrived)
                return exercise.EvacuationEnabled
                    ? Text("已从撤离航标离开，按 R 重来", "Evacuated through the marker. Press R to replay.")
                    : Text("已按要求通过航标，按 R 重来", "Depth marker passed. Press R to restart.");
            if (exercise.IsAtMarker && !exercise.MarkerAvailable)
                return Text("先找回接触，再以规定深度通过航标", "Recover contact before using the exit.");
            if (exercise.IsAtMarker)
                return Text("可按空格停车，再调整深度", "Press Space to stop and adjust depth.");

            string direction = Text("航标在前方", "Marker ahead");
            int angle = Mathf.RoundToInt(Mathf.Abs(offset));
            if (angle > 0)
            {
                direction = offset < 0f ? Text($"航标在左 {angle}°", $"Marker {angle}° left")
                    : Text($"航标在右 {angle}°", $"Marker {angle}° right");
            }

            return direction + Text($"    ·    距圈 {exercise.DistanceToRing:0.0} 米", $"    ·    Ring {exercise.DistanceToRing:0.0} m");
        }

        private void DrawControls(float width, float height)
        {
            const float panelWidth = 694f;
            float left = (width - panelWidth) / 2f;
            float top = height - 170f;
            DrawPanel(new Rect(left, top, panelWidth, 93f));

            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && !IsPaused && !exercise.Arrived;
            GUI.Button(SteeringButton(width, height, 0), Text("左转", "Turn left"), steeringButton);
            GUI.Button(SteeringButton(width, height, 1), Text("右转", "Turn right"), steeringButton);
            for (int i = (int)TelegraphOrder.Reverse; i <= (int)TelegraphOrder.Full; ++i)
            {
                var order = (TelegraphOrder)i;
                GUIStyle style = order == exercise.Order ? selectedGearButton
                    : order == TelegraphOrder.Stop ? stopButton : gearButton;
                var button = new Rect(left + 287f + (i - (int)TelegraphOrder.Reverse) * 78f,
                    height - 155f, 70f, 63f);
                if (GUI.Button(button, TelegraphLabel(order), style))
                    exercise.SetTelegraphOrder(order);
            }
            GUI.enabled = wasEnabled;
        }

        private string TelegraphLabel(TelegraphOrder order)
        {
            return order switch
            {
                TelegraphOrder.Reverse => Text("倒车", "Reverse"),
                TelegraphOrder.Stop => Text("停车", "Stop"),
                TelegraphOrder.Slow => Text("慢进", "Slow"),
                TelegraphOrder.Cruise => Text("巡航", "Cruise"),
                TelegraphOrder.Full => Text("全速", "Full"),
                _ => string.Empty
            };
        }

        private static float InterfaceScale => Mathf.Min(Screen.width / 1080f, Screen.height / 690f);

        private static Rect SteeringButton(float width, float height, int index)
        {
            return new Rect((width - 694f) / 2f + 18f + index * 130f, height - 155f, 122f, 63f);
        }

        private string Text(string zh, string en)
        {
            return chinese ? zh : en;
        }

        private static string Degrees(float angle)
        {
            return (Mathf.RoundToInt(angle) % 360).ToString("000");
        }

        private void SetUpStyles()
        {
            interfaceFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei" }, 24);
            chinese = interfaceFont != null && interfaceFont.HasCharacter('驾') && interfaceFont.HasCharacter('艇');
            heading = MakeStyle(28, TextAnchor.MiddleLeft, true);
            status = MakeStyle(22, TextAnchor.MiddleLeft, true);
            depthNumber = MakeStyle(23, TextAnchor.MiddleLeft, true);
            label = MakeStyle(17, TextAnchor.MiddleLeft, false);
            centerLabel = MakeStyle(18, TextAnchor.MiddleCenter, false);

            buttonTextures = new[]
            {
                MakeTexture(new Color(0.11f, 0.29f, 0.37f)),
                MakeTexture(new Color(0.20f, 0.42f, 0.51f)),
                MakeTexture(new Color(0.06f, 0.38f, 0.33f)),
                MakeTexture(new Color(0.09f, 0.54f, 0.45f)),
                MakeTexture(new Color(0.33f, 0.28f, 0.22f)),
                MakeTexture(new Color(0.48f, 0.38f, 0.27f))
            };
            steeringButton = MakeButton(buttonTextures[0], buttonTextures[1]);
            forwardButton = MakeButton(buttonTextures[2], buttonTextures[3]);
            stopButton = MakeButton(buttonTextures[4], buttonTextures[5]);
            gearButton = new GUIStyle(steeringButton) { fontSize = 17 };
            selectedGearButton = new GUIStyle(forwardButton) { fontSize = 17 };
            turnModeButton = new GUIStyle(steeringButton) { fontSize = 17 };
            precisionModeButton = new GUIStyle(forwardButton) { fontSize = 17 };
            stopButton.fontSize = 17;
            depthButton = MakeButton(buttonTextures[2], buttonTextures[3]);
            depthButton.fontSize = 20;
        }

        private GUIStyle MakeStyle(int size, TextAnchor alignment, bool bold)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                alignment = alignment,
                fontSize = size,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal
            };
            if (chinese)
                style.font = interfaceFont;

            style.normal.textColor = new Color(0.92f, 0.97f, 0.98f);
            return style;
        }

        private GUIStyle MakeButton(Texture2D normal, Texture2D highlighted)
        {
            GUIStyle button = MakeStyle(24, TextAnchor.MiddleCenter, true);
            button.normal.background = normal;
            button.hover.background = highlighted;
            button.active.background = highlighted;
            button.focused.background = normal;
            button.hover.textColor = Color.white;
            button.active.textColor = Color.white;
            button.focused.textColor = Color.white;
            return button;
        }

        private static Texture2D MakeTexture(Color color)
        {
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private static void DrawPanel(Rect rect)
        {
            DrawColor(rect, new Color(0.019f, 0.075f, 0.10f, 0.97f));
        }

        private static void DrawColor(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void OnDestroy()
        {
            Chart?.ReleaseSymbols();
            if (interfaceFont != null)
                Destroy(interfaceFont);

            if (buttonTextures != null)
                foreach (Texture2D texture in buttonTextures)
                    Destroy(texture);
        }
    }
}
