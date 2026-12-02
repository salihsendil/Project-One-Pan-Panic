
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SceneAxisViewShortcuts
{
    private static bool isTopView;
    private static bool isRightView;
    private static bool isFrontView;

    private static bool isOrthographic;

    private static SceneView activeView;

    private static Quaternion startRotation;
    private static Quaternion targetRotation;

    private static Vector3 startPivot;
    private static Vector3 targetPivot;

    private static float fixedSize;

    private static double animationStartTime;
    private const float AnimationDuration = 0.4f;

    static SceneAxisViewShortcuts()
    {
        EditorApplication.update -= AnimateCamera;
    }

    [MenuItem("Tools/Scene View/Toggle Top Bottom _F1")]
    private static void ToggleTopBottom()
    {
        isTopView = !isTopView;

        ToggleView(
            isTopView ? Vector3.down : Vector3.up,
            Vector3.forward
        );
    }

    [MenuItem("Tools/Scene View/Toggle Front Back _F2")]
    private static void ToggleFrontBack()
    {
        isFrontView = !isFrontView;

        ToggleView(
            isFrontView ? Vector3.back : Vector3.forward,
            Vector3.up
        );
    }

    [MenuItem("Tools/Scene View/Toggle Right Left _F3")]
    private static void ToggleRightLeft()
    {
        isRightView = !isRightView;

        ToggleView(
            isRightView ? Vector3.left : Vector3.right,
            Vector3.up
        );
    }

    [MenuItem("Tools/Scene View/Toggle Perspective Orthographic _F4")]
    private static void ToggleProjection()
    {
        SceneView view = SceneView.lastActiveSceneView;

        if (view == null)
            return;

        isOrthographic = !view.orthographic;

        view.orthographic = isOrthographic;
        view.Repaint();
    }

    private static void ToggleView(
        Vector3 direction,
        Vector3 upHint)
    {
        SceneView view = SceneView.lastActiveSceneView;

        if (view == null)
            return;

        activeView = view;

        // Animasyonun o anki kamera deðerlerini al.
        startRotation = view.rotation;
        startPivot = view.pivot;

        // Kamera uzaklýðýný sabitle.
        fixedSize = view.size;

        // Seçili objeyi hedef merkez olarak belirle.
        targetPivot = GetFocusPosition(startPivot);

        // Hedef rotasyonu hesapla.
        targetRotation = Quaternion.LookRotation(
            direction.normalized,
            upHint
        );

        animationStartTime =
            EditorApplication.timeSinceStartup;

        // Önceki animasyonu iptal et.
        EditorApplication.update -= AnimateCamera;
        EditorApplication.update += AnimateCamera;
    }

    private static Vector3 GetFocusPosition(Vector3 fallback)
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
            return fallback;

        Renderer[] renderers =
            selected.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return selected.transform.position;

        Bounds bounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds.center;
    }

    private static void AnimateCamera()
    {
        if (activeView == null)
        {
            EditorApplication.update -= AnimateCamera;
            return;
        }

        float elapsed = (float)(
            EditorApplication.timeSinceStartup -
            animationStartTime
        );

        float t = Mathf.Clamp01(
            elapsed / AnimationDuration
        );

        // Gönderdiðin koddaki ayný geçiþ eðrisi.
        float smoothT = Mathf.SmoothStep(0f, 1f, t);

        activeView.rotation = Quaternion.Slerp(
            startRotation,
            targetRotation,
            smoothT
        );

        activeView.pivot = Vector3.Lerp(
            startPivot,
            targetPivot,
            smoothT
        );

        // Zoom kesinlikle sabit.
        activeView.size = fixedSize;

        activeView.Repaint();

        if (t >= 1f)
        {
            activeView.rotation = targetRotation;
            activeView.pivot = targetPivot;
            activeView.size = fixedSize;

            EditorApplication.update -= AnimateCamera;
        }
    }
}
#endif
