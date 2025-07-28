using UnityEngine;
using DG.Tweening;

public class Animate : MonoBehaviour
{
    private void Start()
    {
        transform.DOScale(Vector3.one * 1.5f, 0.5f)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
