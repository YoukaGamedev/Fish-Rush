using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadePlane : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private List<GameObject> objectsToActivate;
    [SerializeField] private List<GameObject> objectsToDeactivate;

    private void Start()
    {
        MenuUI.Instance.startPanel.SetInactive();
        canvasGroup.alpha = 1;
        FadeOut();
    }

    public void FadeOut()
    {
        StartCoroutine(FadeCor(true));
    }

    public void FadeIn()
    {
        StartCoroutine(FadeCor(false));
    }

    IEnumerator FadeCor(bool fade)
    {
        var startVal = fade ? 1 : 0;
        var endVal = fade ? 0 : 1;

        for (float t = 0; t < 1; t += Time.deltaTime / 0.5f)
        {
            canvasGroup.alpha = Mathf.Lerp(startVal, endVal, t);
            yield return null;
        }

        canvasGroup.alpha = endVal;

        if (!fade)
            SetGameplay();
    }

    private void SetGameplay()
    {
        MenuUI.Instance.startPanel.SetActive();
        UI.LevelUI.Instance.ActivateText();

        for (int i = 0; i < objectsToActivate.Count; i++) objectsToActivate[i].SetActive();
        for (int i = 0; i < objectsToDeactivate.Count; i++) objectsToDeactivate[i].SetInactive();
    }
}
