using DG.Tweening;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class DialoguePanelDisplay : MonoBehaviour, IPointerClickHandler
{
    [Header("Referance")]
    [SerializeField] private TutorialStepManager tutorialStepManager;

    [Header("Panel")]
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private CanvasGroup panelCanvasGroup;
    [SerializeField] private float startPopupScale = 0.6f;
    [SerializeField] private float panelPopupDuration = 0.35f;

    [Header("Dialogue")]
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Vector2 dialogueTextStartPos;
    [SerializeField] private Vector2 dialogueTextOffset = new(0f, 50f);

    [Header("Skip Text")]
    [SerializeField] private TMP_Text skipText;

    private Sequence dialogueSequence;

    private void Awake()
    {
        dialogueText.alpha = 0f;
        dialogueTextStartPos = dialogueText.rectTransform.anchoredPosition;

        panelRect.gameObject.SetActive(false);
    }

    private void Start()
    {
        DOTween.Sequence()
        .Append(skipText.rectTransform.DOScale(1.1f, 0.8f).SetEase(Ease.InOutSine))
        .Join(skipText.DOFade(0.3f, 0.8f).SetEase(Ease.InOutSine))
        .SetLoops(-1, LoopType.Yoyo);

        dialogueSequence = DOTween.Sequence();
        dialogueSequence.Append(dialogueText.rectTransform.DOAnchorPos(dialogueTextStartPos, 0.5f).SetEase(Ease.OutCubic));
        dialogueSequence.Join(dialogueText.DOFade(1f, 0.5f).SetEase(Ease.OutCubic));
        dialogueSequence.SetAutoKill(false).Pause();
    }

    public async Task Open()
    {
        panelRect.gameObject.SetActive(true);
        panelCanvasGroup.alpha = 0f;
        panelRect.localScale = Vector3.one * startPopupScale;

        await Task.Yield();

        Sequence panelSequence = DOTween.Sequence().SetAutoKill(true);
        panelSequence.Append(panelRect.DOScale(Vector3.one, panelPopupDuration).SetEase(Ease.OutBack));
        panelSequence.Join(panelCanvasGroup.DOFade(1f, panelPopupDuration));

        await panelSequence.AsyncWaitForCompletion();
    }

    public void Close()
    {
        panelRect.DOScale(Vector3.zero, panelPopupDuration).SetEase(Ease.InBack)
            .OnComplete(() => panelRect.gameObject.SetActive(false));
    }

    public void SetDialogue(string msg)
    {
        dialogueText.rectTransform.anchoredPosition = dialogueTextStartPos - dialogueTextOffset;
        dialogueText.text = msg;
        dialogueSequence.Restart();
    }

    public void ShowSkipText(bool isShow)
    {
        skipText.gameObject.SetActive(isShow);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        tutorialStepManager.OnDialogueWindowSkipTap();
    }
}
