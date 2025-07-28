using System;
using UnityEngine;
using Analytics;

public class GameC : MonoSingleton<GameC>
{
    public event Action OnInitComplite;
    public event Action<int> OnLevelStartLoading;
    public event Action<int> OnLevelLoaded;
    public event Action<bool> OnLevelEnd;
    public event Action OnLevelStart;
    public event Action OnFinishTriggered;
    public event Action OnLevelWin;
    public event Action OnLevelLose;
    private bool _win;
    private bool _lose;

    private void Start()
    {
        LevelsController.Instance.OnLevelLoaded += InvokeOnLevelLoaded;
        Application.targetFrameRate = 60;
        this.DoAfterNextFrameCoroutine(() =>
        {
            OnInitComplite?.Invoke();
            AnalyticsHelper.Init();
            LoadLevel();
        });
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKey(KeyCode.C))
        {
            SLS.Data.Game.Coins.Value += 10;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            LevelEnd(true);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            LevelEnd(false);
        }
    }
#endif

    public void LeveStart()
    {
        AnalyticsHelper.StartLevel();
        AppMetrica.Instance.ReportEvent("level_start");
        AppMetrica.Instance.SendEventsBuffer();
        OnLevelStart?.Invoke();
    }

    public void LoadLevel()
    {
        _win = _lose = false;
        SLS.Save();
        var levelNumber = SLS.Data.Game.Level.Value;
        OnLevelStartLoading?.Invoke(levelNumber);
    }

    public void FinishTriggered()
    {
        OnFinishTriggered?.Invoke();
    }

    private void InvokeOnLevelLoaded()
    {
        var levelNumber = SLS.Data.Game.Level.Value;
        OnLevelLoaded?.Invoke(levelNumber);
    }

    public void LevelEnd(bool playerWin)
    {
        if (_win || _lose) return;

        AppMetrica.Instance.ReportEvent("level_finish");
        AppMetrica.Instance.SendEventsBuffer();

        if (playerWin)
        {
            _win = true;
            OnLevelWin?.Invoke();
            AnalyticsHelper.CompleteLevel();
        }
        else
        {
            _lose = true;
            OnLevelLose?.Invoke();
            AnalyticsHelper.FailLevel();
        }

        OnLevelEnd?.Invoke(playerWin);
    }

    public void NextLevel() => LoadLevel();

    public void RestartLevel() => LoadLevel();
}