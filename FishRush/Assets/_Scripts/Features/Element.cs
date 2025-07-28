using UnityEngine;
using DG.Tweening;

public class ScaleEntity : MonoBehaviour
{
    [SerializeField] private float delayTime;

    [Header("Animation Params")]
    [SerializeField] private int loopsCount = 8;
    public bool animateOnEnable;
    private Tween _animateTween;

    private void OnEnable()
    {
        transform.localScale = Vector3.zero;
        transform.DOScale(Vector3.one, 0.2f)
            .SetDelay(delayTime)
            .OnComplete(() =>
            {
                transform.DOPunchScale(Vector3.one * 0.1f, 0.3f)
                    .OnComplete(() =>
                    {
                        if (animateOnEnable) Animate();
                    });
            }
            );
    }

    public void Animate()
    {
        _animateTween = transform.DOScale(Vector3.one * 1.5f, 0.35f).SetLoops(loopsCount, LoopType.Yoyo);
    }

    private void DeActivate()
    {
        _animateTween.Kill();
        transform.DOScale(Vector3.zero, 0.2f);
    }
}