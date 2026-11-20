using UnityEditor;

[CustomEditor(typeof(RotatingPlatform))]
public class RotatingPlatformEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawPropertiesExcluding(
            serializedObject,
            "shakeDuration",
            "shakeStrength",
            "shakeVibrato",
            "shakeRandomness"
        );

        SerializedProperty visualTransform =
            serializedObject.FindProperty("visualTransform");

        if (visualTransform.objectReferenceValue != null)
        {
            EditorGUILayout.Space(5);
            //EditorGUILayout.LabelField("Shake Settings", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(serializedObject.FindProperty("shakeDuration"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shakeStrength"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shakeVibrato"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shakeRandomness"));
        }

        serializedObject.ApplyModifiedProperties();
    }
}
