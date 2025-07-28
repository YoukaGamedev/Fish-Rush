using UnityEngine;
using DG.Tweening;

public class FishiFish : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(ObjectsTags.Player))
        {
            PlayerTriggered();
        }
    }

    private void PlayerTriggered()
    {
        transform.DORotate(transform.forward * 270f, 1f);
        transform.DOJump(transform.position + Vector3.up * 0.5f, 2, 1, 0.5f)
            .OnComplete(() =>
            {
                transform.DOScale(Vector3.zero, 0.2f)
                .OnComplete(() => Destroy(gameObject));
            });
    }
}
