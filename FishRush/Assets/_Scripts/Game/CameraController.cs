using System.Collections;
using UnityEngine;
using DG.Tweening;

public class CameraController : MonoSingleton<CameraController>
{
    [SerializeField] private Vector3 finishPos;
    [SerializeField] private Vector3 finishRotation;

    public bool finish;

    private void Start()
    {
        GameC.Instance.OnFinishTriggered += SetFinish;
    }

    private void SetFinish()
    {
        IEnumerator RotateCam()
        {
            var startRot = transform.localEulerAngles;
            var startPos = transform.localPosition;
            for (float t = 0; t < 1; t += Time.deltaTime)
            {
                transform.localPosition = Vector3.Lerp(startPos, finishPos, t);
                transform.localEulerAngles = Vector3.Lerp(startRot, finishRotation, t);
                yield return null;
            }
            transform.localPosition = finishPos;
            transform.localEulerAngles = finishRotation;
        }

        StartCoroutine(RotateCam());
    }

    private void OnDestroy()
    {
        GameC.Instance.OnFinishTriggered -= SetFinish;
    }

    public void Shake()
    {
        transform.DOShakePosition(0.25f, 1, 1, 30, false, true);
    }
}
