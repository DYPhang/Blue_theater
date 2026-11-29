using UnityEngine;

/// <summary>
/// 舰船实体：统一属性 + 占位显示（阶段 T2）。
/// 数值常量集中在 GameConfig；这里保存运行时状态并对外暴露只读属性。
/// </summary>
public class Ship : MonoBehaviour
{
    private float maxHp;
    private float hp;
    private float heading;   // 朝向角度（度）：0 = 朝右(+x)，逆时针为正
    private bool  alive;
    private bool  isOwn;

    // ---- 只读属性（供后续任务读取） ----
    public float MaxHP   => maxHp;
    public float HP      => hp;
    public float Heading => heading;
    public bool  IsAlive => alive;
    public bool  IsOwn   => isOwn;

    // ---- 配置数值（来自 GameConfig 常量区） ----
    public float Speed  => GameConfig.ShipSpeed;
    public float Range  => GameConfig.ShipRange;
    public float Damage => GameConfig.ShipDamage;

    /// <summary>位置（2D，映射到 Transform）。</summary>
    public Vector2 Position
    {
        get => transform.position;
        set => transform.position = new Vector3(value.x, value.y, transform.position.z);
    }

    /// <summary>用占位常量初始化一艘船（由 GameManager 调用）。</summary>
    public void Init(Vector2 pos, float headingDeg, bool own)
    {
        maxHp = GameConfig.ShipMaxHp;
        hp = maxHp;
        heading = headingDeg;
        alive = true;
        isOwn = own;
        Position = pos;
    }
}
