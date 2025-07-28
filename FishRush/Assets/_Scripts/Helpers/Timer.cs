using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private int _seconds;
    private WaitForSeconds waitForSeconds = new WaitForSeconds(1);

    private void Start()
    {
        GameC.Instance.OnLevelStart += StartTimer;
        GameC.Instance.OnLevelLose += Finish;
        GameC.Instance.OnLevelWin += Finish;
    }

    private void StartTimer()
    {
        _seconds = 0;
        StartCoroutine(TimeCounter());
    }

    private IEnumerator TimeCounter()
    {
        yield return waitForSeconds;
        _seconds++;
        StartCoroutine(TimeCounter());
    }

    private void Finish()
    {
        SLS.Data.Game.LevelTime.Value = _seconds;
        StopAllCoroutines();
    }
}