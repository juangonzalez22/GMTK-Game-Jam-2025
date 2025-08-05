// Assets/Editor/PlayerPrefsEditor.cs
using UnityEditor;
using UnityEngine;

public class PlayerPrefsEditor : EditorWindow
{
    private string key = "";
    private string value = "";
    private string status = "";

    [MenuItem("Tools/PlayerPrefs Editor")]
    public static void ShowWindow()
    {
        GetWindow<PlayerPrefsEditor>("PlayerPrefs Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("🔧 PlayerPrefs Editor", EditorStyles.boldLabel);
        GUILayout.Space(10);

        key = EditorGUILayout.TextField("Clave", key);
        value = EditorGUILayout.TextField("Valor", value);

        GUILayout.Space(10);

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("🔍 Leer"))
        {
            if (PlayerPrefs.HasKey(key))
            {
                value = PlayerPrefs.GetString(key);
                status = $"✅ Clave encontrada. Valor: {value}";
            }
            else
            {
                status = "❌ Clave no encontrada.";
            }
        }

        if (GUILayout.Button("💾 Guardar"))
        {
            PlayerPrefs.SetString(key, value);
            PlayerPrefs.Save();
            status = $"✅ Clave guardada.";
        }

        if (GUILayout.Button("🗑️ Borrar"))
        {
            if (PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.DeleteKey(key);
                status = "🗑️ Clave eliminada.";
            }
            else
            {
                status = "❌ Clave no existe.";
            }
        }

        GUILayout.EndHorizontal();

        GUILayout.Space(10);
        EditorGUILayout.HelpBox(status, MessageType.Info);
    }
}
