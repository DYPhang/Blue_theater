using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    internal sealed class NavigationChart
    {
        private static readonly Color BoatColor = new Color(0.50f, 0.99f, 0.84f);
        private static readonly Color MarkerColor = new Color(1f, 0.78f, 0.48f);
        private static readonly Color ReportColor = new Color(0.42f, 0.79f, 1f);
        private static readonly Color ExpiredReportColor = new Color(0.67f, 0.77f, 0.87f, 0.56f);
        private readonly Vector2 origin;
        private Texture2D boatArrow;
        private Texture2D markerRing;
        private Texture2D reportRing;

        internal NavigationChart(Vector3 start)
        {
            origin = EastAndSouth(start);
        }

        internal Projection Project(Rect plot, Vector3 boat, Vector3 marker, ObservationReport? latest = null)
        {
            Vector2 markerPosition = EastAndSouth(marker);
            Vector2 center = (origin + markerPosition) * 0.5f;
            Vector2 boatOffset = EastAndSouth(boat) - center;
            Vector2 markerOffset = markerPosition - center;
            float halfSpan = Mathf.Max(16f, Mathf.Max(MaxAxis(boatOffset), MaxAxis(markerOffset)) + 5f);
            if (latest is ObservationReport report)
                halfSpan = Mathf.Max(halfSpan, MaxAxis(EastAndSouth(report.Center) - center) + report.Radius + 2f);
            float pixelsPerMetre = Mathf.Min(plot.width, plot.height) / (2f * halfSpan);
            return new Projection(plot.center, center, pixelsPerMetre);
        }

        internal void Draw(Rect plot, NavigationCourse exercise, ObservationReport? latest)
        {
            if (boatArrow == null)
            {
                boatArrow = CreateSymbol(false);
                markerRing = CreateSymbol(true);
                reportRing = CreateSymbol(true, dashed: true);
            }

            Vector3 boat = exercise.Boat.transform.position;
            Projection projection = Project(plot, boat, exercise.TargetPosition, latest);
            Vector2 marker = projection.ToScreen(exercise.TargetPosition);
            float diameter = Mathf.Max(12f, 2f * NavigationCourse.GoalRadius * projection.PixelsPerMetre);
            Color previousColor = GUI.color;
            if (latest is ObservationReport report)
            {
                GUI.color = report.Expired ? ExpiredReportColor : ReportColor;
                float size = Mathf.Max(14f, 2f * report.Radius * projection.PixelsPerMetre);
                DrawSymbol(projection.ToScreen(report.Center), size, reportRing);
            }
            GUI.color = exercise.Arrived ? BoatColor : MarkerColor;
            DrawSymbol(marker, diameter, markerRing);

            Vector2 point = projection.ToScreen(boat);
            Matrix4x4 previousMatrix = GUI.matrix;
            GUI.matrix = previousMatrix * Matrix4x4.TRS(point, Quaternion.Euler(0f, 0f, exercise.Heading), Vector3.one);
            GUI.color = BoatColor;
            DrawSymbol(Vector2.zero, 25f, boatArrow);
            GUI.matrix = previousMatrix;
            GUI.color = previousColor;
        }

        internal void ReleaseSymbols()
        {
            if (boatArrow != null)
                Object.Destroy(boatArrow);
            if (markerRing != null)
                Object.Destroy(markerRing);
            if (reportRing != null)
                Object.Destroy(reportRing);
        }

        private static void DrawSymbol(Vector2 center, float size, Texture2D symbol)
        {
            float half = size * 0.5f;
            GUI.DrawTexture(new Rect(center.x - half, center.y - half, size, size), symbol);
        }

        private static Texture2D CreateSymbol(bool ring, bool dashed = false)
        {
            const int resolution = 64;
            var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            var pixels = new Color32[resolution * resolution];
            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    var point = new Vector2(x + 0.5f, y + 0.5f) / (resolution * 0.5f) - Vector2.one;
                    float radius = point.sqrMagnitude;
                    bool filled = ring
                        ? radius >= 0.76f && radius <= 1f
                        : point.y > -0.7f && Mathf.Abs(point.x) < 0.54f * (0.9f - point.y);
                    if (filled && dashed)
                        filled = Mathf.Cos(8f * Mathf.Atan2(point.y, point.x)) > -0.2f;
                    pixels[y * resolution + x] = new Color32(255, 255, 255, filled ? (byte)255 : (byte)0);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static float MaxAxis(Vector2 offset)
        {
            return Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.y));
        }

        // World +X is east, and world +Z is north. GUI Y increases downward.
        private static Vector2 EastAndSouth(Vector3 point)
        {
            return new Vector2(point.x, -point.z);
        }

        internal readonly struct Projection
        {
            private readonly Vector2 screenCenter;
            private readonly Vector2 worldCenter;
            internal float PixelsPerMetre { get; }

            internal Projection(Vector2 screenCenter, Vector2 worldCenter, float pixelsPerMetre)
            {
                this.screenCenter = screenCenter;
                this.worldCenter = worldCenter;
                PixelsPerMetre = pixelsPerMetre;
            }

            internal Vector2 ToScreen(Vector3 point)
            {
                return screenCenter + (EastAndSouth(point) - worldCenter) * PixelsPerMetre;
            }
        }
    }
}
