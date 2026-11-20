using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TEST_Script_Class : MonoBehaviour
{
    [SerializeField] private RectTransform dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    [SerializeField] private Vector2 textStartPos;
    [SerializeField] private Vector2 textOffset;

    [SerializeField] private Button button;

    private Sequence textSequence;

    private void Awake()
    {

        textStartPos = dialogueText.rectTransform.anchoredPosition;

        //dialoguePanel.transform.localScale = Vector3.zero;
        //dialoguePanel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).SetUpdate(true);

    }

    private void OnEnable()
    {
        button.onClick.AddListener(AnimateText);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(AnimateText);
    }

    private void Start()
    {
        textSequence = DOTween.Sequence()

        .Append(
            dialogueText.rectTransform
                .DOAnchorPos(textStartPos, 0.5f)
                .SetEase(Ease.OutCubic)
        )

        .Join(
            dialogueText.DOFade(1f, 0.5f)
                .SetEase(Ease.OutCubic)
        )

        .SetAutoKill(false).Pause();
    }

    private void Update()
    {

    }

    [ContextMenu("Animate Text")]
    private void AnimateText()
    {
        dialogueText.alpha = 0f;
        dialogueText.rectTransform.anchoredPosition = textStartPos - textOffset;

        textSequence.Restart();
    }

}
