using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestFish : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float time;
    [SerializeField] private float horizontalSpeed;
    [SerializeField] private float forwardSpeed;

    // private void Update()
    // {
    //     if (Mathf.Abs(SwerveInputSystem.Instance.MoveFactorX) > 100) return;

    //     playerTransform.Translate((Vector3.right * horizontalSpeed * SwerveInputSystem.Instance.MoveFactorX), Space.Self);

    //     transform.Translate(transform.forward * forwardSpeed * Time.deltaTime, Space.World);

    // }

    private void Move()
    {
        StartCoroutine(MoveCor());

        IEnumerator MoveCor()
        {
            var startPos = transform.position;
            var endPos = transform.position + transform.forward * 5;
            for (float t = 0; t < 1; t += Time.deltaTime / time)
            {
                transform.position = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }
            transform.position = endPos;
        }
    }
}
