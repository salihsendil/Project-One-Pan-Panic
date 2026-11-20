
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class CastShadowTool : EditorWindow
{
    [SerializeField]
    private List<GameObject> targetObjects = new();

    [MenuItem("Tools/Rendering/Cast Shadow Tool")]
    private static void OpenWindow()
    {
        GetWindow<CastShadowTool>("Cast Shadow Tool");
    }

    private void OnGUI()
    {
        GUILayout.Label("Cast Shadow Tool", EditorStyles.boldLabel);

        EditorGUILayout.Space();

        SerializedObject serializedObject = new SerializedObject(this);
        serializedObject.Update();

        SerializedProperty listProperty =
            serializedObject.FindProperty(nameof(targetObjects));

        EditorGUILayout.PropertyField(listProperty, true);

        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space();

        bool hasValidObject = targetObjects != null &&
                              targetObjects.Exists(x => x != null);

        using (new EditorGUI.DisabledScope(!hasValidObject))
        {
            if (GUILayout.Button("Cast Shadows ON"))
                SetCastShadows(ShadowCastingMode.On);

            if (GUILayout.Button("Cast Shadows OFF"))
                SetCastShadows(ShadowCastingMode.Off);
        }
    }

    private void SetCastShadows(ShadowCastingMode mode)
    {
        HashSet<Renderer> renderers = new();

        foreach (GameObject target in targetObjects)
        {
            if (target == null)
                continue;

            Renderer[] childRenderers =
                target.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in childRenderers)
            {
                if (renderer is MeshRenderer ||
                    renderer is SkinnedMeshRenderer)
                {
                    renderers.Add(renderer);
                }
            }
        }

        List<Object> changedRenderers = new();

        foreach (Renderer renderer in renderers)
        {
            if (renderer != null &&
                renderer.shadowCastingMode != mode)
            {
                changedRenderers.Add(renderer);
            }
        }

        if (changedRenderers.Count == 0)
        {
            Debug.Log("No renderers need updating.");
            return;
        }

        Undo.RecordObjects(
            changedRenderers.ToArray(),
            "Change Cast Shadows"
        );

        foreach (Object obj in changedRenderers)
        {
            Renderer renderer = (Renderer)obj;
            renderer.shadowCastingMode = mode;
            EditorUtility.SetDirty(renderer);
        }

        Debug.Log(
            $"Cast Shadows updated: {changedRenderers.Count} renderers."
        );
    }
}
