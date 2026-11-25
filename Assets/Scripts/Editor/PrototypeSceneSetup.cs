#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// 编辑器菜单：一键生成原型场景（相机 + GameManager）。
/// 用法：菜单栏点 “Blue Theater” → “Setup Prototype Scene”。
/// </summary>
public static class PrototypeSceneSetup
{
    [MenuItem("Blue Theater/Setup Prototype Scene")]
    public static void Setup()
    {
        const string scenePath = "Assets/Scenes/Main.unity";

        // 新建空场景并设为当前
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 相机
        GameObject camGO = new GameObject("Main Camera");
        camGO.AddComponent<Camera>();
        camGO.AddComponent<AudioListener>();

        // 游戏总控
        GameObject gmGO = new GameObject("GameManager");
        gmGO.AddComponent<GameManager>();

        // 保存场景
        EditorSceneManager.SaveScene(
            EditorSceneManager.GetActiveScene(), scenePath);

        // 加入 Build Settings
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        Debug.Log("[Blue Theater] 原型场景已生成: " + scenePath + "，点 Play 即可运行。");
    }
}
#endif
