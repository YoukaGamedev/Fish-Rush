using UnityEngine;
using DG.Tweening;

public class CanvasObject : MonoBehaviour
{
    private Transform oldParent;

    private void Start()
    {
        oldParent = transform.parent;
        transform.SetParent(null);
        transform
            .DOScale(Vector3.one * 2, 0.2f)
            .OnComplete(() => transform.SetParent(oldParent));
    }
}