using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class Deactivate : MonoBehaviour
{
    [SerializeField] private float delayTime = 2;
    [SerializeField] private float fadeTime = 0.5f;
    [SerializeField] private AnimationCurve fadeCurve;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        IEnumerator FadeOut()
        {
            yield return new WaitForSeconds(delayTime);
            for (float t = 0; t < 1; t += Time.deltaTime / fadeTime)
            {
                canvasGroup.alpha = Mathf.Lerp(1, 0, fadeCurve.Evaluate(t));
                yield return null;
            }

            gameObject.SetInactive();
        }

        StartCoroutine(FadeOut());
    }
}