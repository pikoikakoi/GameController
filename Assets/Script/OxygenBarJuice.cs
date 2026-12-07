using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class OxygenBarJuice : MonoBehaviour
{
    [SerializeField] private RectTransform target;   // bar oksigen (atau wadahnya)
    [SerializeField] private Image flashImage;       // opsional: isi bar
    [SerializeField] private Color flashColor = Color.white;

    [Header("Tuning")]
    [SerializeField] private float punch = 0.25f;     // 0.25 = membesar 25%
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private float shakeStrength = 8f; // piksel canvas

    private Vector3 baseScale;
    private Vector2 basePos;
    private Color baseColor;

    void Awake()
    {
        baseScale = target.localScale;
        basePos = target.anchoredPosition;
        if (flashImage != null) baseColor = flashImage.color;
    }

    public void Play()
    {
        if (target == null) return;

        ResetState();

        target.DOPunchScale(Vector3.one * punch, duration, 6, 0.5f)
            .SetUpdate(true)
            .SetLink(target.gameObject);

        target.DOShakeAnchorPos(duration, shakeStrength, 20, 90f, false, true)
            .SetUpdate(true)
            .SetLink(target.gameObject);

        if (flashImage != null)
        {
            flashImage.color = flashColor;
            flashImage.DOColor(baseColor, duration)
                    .SetUpdate(true)
                    .SetLink(flashImage.gameObject);
        }
    }

    void ResetState()
    {
        if (target != null)
        {
            target.DOKill();
            target.localScale = baseScale;
            target.anchoredPosition = basePos;
        }

        if (flashImage != null)
        {
            flashImage.DOKill();
            flashImage.color = baseColor;
        }
    }

    void OnDisable()
    {
        ResetState();
    }
}