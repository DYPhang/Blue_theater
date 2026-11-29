using UnityEngine;

/// <summary>
/// 原型总控：生成静态海域、岛屿与边界（T1），并生成己方舰船（T2）。
/// 海面用相机背景色表示，岛屿、边界和舰船用纯色矩形占位。
/// </summary>
public class GameManager : MonoBehaviour
{
    public Ship OwnShip { get; private set; }   // 己方舰船引用（供后续任务）

    void Awake()
    {
        SetupCamera();
        SpawnIslands();
        SpawnBoundary();
        SpawnOwnShip();
    }

    void SetupCamera()
    {
        Camera cam = FindFirstObjectByType<Camera>();
        if (cam == null) return;

        cam.orthographic = true;
        cam.orthographicSize = GameConfig.MapHeight / 2f;
        cam.backgroundColor = GameConfig.SeaColor;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.transform.rotation = Quaternion.identity;
    }

    void SpawnIslands()
    {
        float[,] islands = GameConfig.Islands;
        for (int i = 0; i < islands.GetLength(0); i++)
        {
            Vector2 center = new Vector2(islands[i, 0], islands[i, 1]);
            Vector2 size   = new Vector2(islands[i, 2], islands[i, 3]);
            CreateBox("Island_" + i, center, size, GameConfig.IslandColor);
        }
    }

    void SpawnBoundary()
    {
        float t = GameConfig.BoundaryThickness;
        float w = GameConfig.MapWidth;
        float h = GameConfig.MapHeight;

        CreateBox("Boundary_Top",    new Vector2(0f,  h / 2f + t / 2f), new Vector2(w + 2f * t, t), GameConfig.BoundaryColor);
        CreateBox("Boundary_Bottom", new Vector2(0f, -h / 2f - t / 2f), new Vector2(w + 2f * t, t), GameConfig.BoundaryColor);
        CreateBox("Boundary_Left",   new Vector2(-w / 2f - t / 2f, 0f), new Vector2(t, h + 2f * t), GameConfig.BoundaryColor);
        CreateBox("Boundary_Right",  new Vector2( w / 2f + t / 2f, 0f), new Vector2(t, h + 2f * t), GameConfig.BoundaryColor);
    }

    void SpawnOwnShip()
    {
        GameObject go = CreateBox("OwnShip", GameConfig.OwnShipStartPos, GameConfig.ShipSize, GameConfig.OwnShipColor);
        Ship ship = go.AddComponent<Ship>();
        ship.Init(GameConfig.OwnShipStartPos, 0f, true);
        OwnShip = ship;
    }

    /// <summary>创建一个纯色矩形占位对象。</summary>
    static GameObject CreateBox(string name, Vector2 center, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.position = new Vector3(center.x, center.y, 0f);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        go.AddComponent<SpriteRenderer>().sprite = CreateSquareSprite(color);
        return go;
    }

    /// <summary>程序化生成一张纯色方块精灵（无需美术资源）。</summary>
    static Sprite CreateSquareSprite(Color color)
    {
        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
    }
}
