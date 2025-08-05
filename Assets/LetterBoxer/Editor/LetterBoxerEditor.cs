using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LetterBoxer))]
public class LetterBoxerEditor : Editor
{
    SerializedProperty matteColorProp;
    SerializedProperty referenceModeProp;
    SerializedProperty xProp;
    SerializedProperty yProp;
    SerializedProperty widthProp;
    SerializedProperty heightProp;
    SerializedProperty onAwakeProp;
    SerializedProperty checkResChangeProp; // renamed

    void OnEnable()
    {
        matteColorProp = serializedObject.FindProperty("matteColor");
        referenceModeProp = serializedObject.FindProperty("referenceMode");
        xProp = serializedObject.FindProperty("x");
        yProp = serializedObject.FindProperty("y");
        widthProp = serializedObject.FindProperty("width");
        heightProp = serializedObject.FindProperty("height");
        onAwakeProp = serializedObject.FindProperty("onAwake");
        checkResChangeProp = serializedObject.FindProperty("checkResolutionChange");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(matteColorProp, new GUIContent("Matte Color", "The color to use for the matte bars"));
        EditorGUILayout.PropertyField(referenceModeProp, new GUIContent("Reference Mode", "Use aspect ratio or resolution to calculate letterboxing"));

        LetterBoxer.ReferenceMode currentMode = (LetterBoxer.ReferenceMode)referenceModeProp.enumValueIndex;
        EditorGUI.indentLevel++;
        if (currentMode == LetterBoxer.ReferenceMode.DesignedAspectRatio)
        {
            EditorGUILayout.PropertyField(xProp, new GUIContent("Aspect X", "The X portion of the aspect ratio"));
            EditorGUILayout.PropertyField(yProp, new GUIContent("Aspect Y", "The Y portion of the aspect ratio"));
        }
        else
        {
            EditorGUILayout.PropertyField(widthProp, new GUIContent("Width", "The width in pixels"));
            EditorGUILayout.PropertyField(heightProp, new GUIContent("Height", "The height in pixels"));
        }
        EditorGUI.indentLevel--;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Calculate Settings", EditorStyles.boldLabel);
        EditorGUI.indentLevel++;
        EditorGUILayout.PropertyField(onAwakeProp, new GUIContent("On Awake", "Apply letterboxing on Awake"));
        EditorGUILayout.PropertyField(checkResChangeProp, new GUIContent("On Resolution Change", "Apply letterboxing when the screen resolution changes"));
        EditorGUI.indentLevel--;

        serializedObject.ApplyModifiedProperties();
    }
}
