
using UnityEditor;
using UnityEngine;

public class GrokSettingsEditor : EditorWindow
{
    private GrokSettings settings;

    [MenuItem("Edit/Project Settings/Grok Settings")]
    public static void ShowWindow()
    {
        var window = GetWindow<GrokSettingsEditor>("Grok Settings");
        window.minSize = new Vector2(420, 240);
        window.Show();
    }

    private void OnEnable()
    {
        settings = GrokSettings.LoadOrCreate();
    }

    private void OnGUI()
    {
        if (settings == null)
        {
            EditorGUILayout.HelpBox("Could not load GrokSettings.", MessageType.Error);
            return;
        }

        EditorGUILayout.LabelField("Grok API Configuration", EditorStyles.boldLabel);
        settings.apiKey = EditorGUILayout.PasswordField("API Key", settings.apiKey);
        settings.baseUrl = EditorGUILayout.TextField("Base URL", settings.baseUrl);
        settings.defaultModel = EditorGUILayout.TextField("Default Model", settings.defaultModel);

        GUILayout.Space(10);
        if (GUILayout.Button("Save"))
        {
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
        }

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("Never commit real API keys. Inject at build time or use platform secure storage.", MessageType.Info);
    }
}
