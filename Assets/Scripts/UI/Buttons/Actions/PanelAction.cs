using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(UIButtonHandler))]
public class PanelAction : BaseUIButtonAction
{
    [Header("References")]
    [SerializeField] private CanvasGroup background;
    [SerializeField] private GameObject panel;

    [Header("Background Settings")]
    [SerializeField] private float backgroundAlpha = 1f;
    [SerializeField] private float backgroundDuration = 0.25f;

    private void Awake()
    {
        if (background != null)
        {
            background.alpha = 0f;
            background.gameObject.SetActive(false);
        }

        panel.SetActive(false);
        panel.transform.localScale = Vector3.zero;
    }

    public override void Execute()
    {
        bool willOpen = !panel.activeSelf;

        if (background != null)
            background.DOKill();

        panel.transform.DOKill();

        if (willOpen)
        {
            if (background != null)
            {
                background.gameObject.SetActive(true);
                background.DOFade(backgroundAlpha, backgroundDuration).SetUpdate(true);
            }

            panel.SetActive(true);
            panel.transform.localScale = Vector3.zero;
            panel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        else
        {
            panel.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
            {
                panel.SetActive(false);

                if (background != null)
                {
                    background.DOFade(0f, backgroundDuration).SetUpdate(true).OnComplete(() =>
                    {
                        background.gameObject.SetActive(false);
                    });
                }
            });
        }
    }
}