using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LoadSceneAction))]
public class LoadSceneActionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        GUI.enabled = false;
        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
        GUI.enabled = true;

        EditorGUILayout.Space(2);

        SerializedProperty reloadCurrentSceneProp = serializedObject.FindProperty("reloadCurrentScene");
        SerializedProperty sceneToLoadProp = serializedObject.FindProperty("sceneToLoad");

        EditorGUILayout.PropertyField(reloadCurrentSceneProp);


        if (reloadCurrentSceneProp.boolValue == false)
        {
            EditorGUILayout.Space(2);
            EditorGUILayout.PropertyField(sceneToLoadProp);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
