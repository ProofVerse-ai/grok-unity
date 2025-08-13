
using UnityEngine;

[CreateAssetMenu(fileName = "GrokSettings", menuName = "Grok/Settings", order = 0)]
public class GrokSettings : ScriptableObject
{
    [Header("Grok API")]
    [Tooltip("API key for Grok; do NOT commit real keys. Use env vars or CI injection for production.")]
    public string apiKey;

    [Tooltip("Base URL for Grok API. Placeholder; replace with actual endpoint.")]
    public string baseUrl = "https://api.grok.example/v1";

    [Tooltip("Default model name, e.g., grok-2 (placeholder).")]
    public string defaultModel = "grok-2";

    public static GrokSettings LoadOrCreate()
    {
        var settings = Resources.Load<GrokSettings>("GrokSettings");
        #if UNITY_EDITOR
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<GrokSettings>();
            System.IO.Directory.CreateDirectory("Assets/Resources");
            UnityEditor.AssetDatabase.CreateAsset(settings, "Assets/Resources/GrokSettings.asset");
            UnityEditor.AssetDatabase.SaveAssets();
        }
        #endif
        return settings;
    }
}
