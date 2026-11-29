using UnityEngine;

/// <summary>
/// 集中存放所有可调数值常量，便于统一调整。
/// （阶段 T1 只有地图相关；舰船属性在后续任务加入）
/// </summary>
public static class GameConfig
{
    // ---- 地图 ----
    public const float MapWidth  = 20f;   // 地图宽度（世界单位）
    public const float MapHeight = 12f;   // 地图高度（世界单位）
    public const float BoundaryThickness = 0.2f; // 边界线粗细

    public static readonly Color SeaColor      = new Color(0.10f, 0.32f, 0.55f); // 海面
    public static readonly Color IslandColor   = new Color(0.36f, 0.55f, 0.30f); // 岛屿
    public static readonly Color BoundaryColor = new Color(0.85f, 0.25f, 0.25f); // 边界

    // 岛屿占位：{ 中心x, 中心y, 宽, 高 }
    public static readonly float[,] Islands =
    {
        { -6f,  3.0f, 3f, 2f  },
        {  5f, -2.0f, 4f, 1.5f },
        {  1f,  4.5f, 2f, 2f  },
    };

    // ---- 舰船（占位属性） ----
    public const float ShipSpeed  = 3f;    // 移动速度（单位/秒）
    public const float ShipRange  = 4f;    // 射程（世界单位）
    public const float ShipDamage = 25f;   // 单次伤害
    public const float ShipMaxHp  = 100f;  // 最大血量

    public static readonly Color OwnShipColor = new Color(0.20f, 0.65f, 0.95f); // 己方舰船（浅蓝）
    public static readonly Vector2 ShipSize   = new Vector2(1.5f, 0.8f);        // 舰船占位尺寸（长, 宽）
    public static readonly Vector2 OwnShipStartPos = new Vector2(-7f, -3f);     // 己方初始位置

    /// <summary>把坐标限制在地图边界内（后续 T4 移动时复用）。</summary>
    public static Vector2 ClampToMap(Vector2 pos)
    {
        float halfW = MapWidth / 2f;
        float halfH = MapHeight / 2f;
        return new Vector2(
            Mathf.Clamp(pos.x, -halfW, halfW),
            Mathf.Clamp(pos.y, -halfH, halfH));
    }
}
