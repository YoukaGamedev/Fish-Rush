using UnityEngine;
using Facebook.Unity;

namespace Analytics
{
    public static class AnalyticsHelper
    {
        static bool _levelWasStarted;

        static int GetCurrentLevelIndex()
        {
            return PlayerPrefs.GetInt("AH_GA_Level", 1);
        }

        static string GetCurrentLevelName()
        {
            return string.Format("Level_{0}", GetCurrentLevelIndex());
        }

        static void IncrementLevel()
        {
            int curLevel = GetCurrentLevelIndex();
            PlayerPrefs.SetInt("AH_GA_Level", curLevel + 1);
            PlayerPrefs.Save();
        }

        public static void Init()
        {
            if (FB.IsInitialized)
                FB.ActivateApp();
            else
                FB.Init(() => FB.ActivateApp());

            //SLS.Data.Game.LevelMax.Value = 0;
        }

        public static void StartLevel()
        {
            _levelWasStarted = true;
            //AdjustManager.Instance.SendLevelStartEvent(SLS.Data.Game.Level.Value);
        }

        public static void CompleteLevel()
        {
            if (!_levelWasStarted)
                return;

            SLS.Data.Game.LevelMax.Value++;
            //AdjustManager.Instance.SendLevelWinEvent(SLS.Data.Game.Level.Value, SLS.Data.Game.LevelTime.Value);

            SLS.Data.Game.LevelTime.Value = 0;

            IncrementLevel();
            SLS.Data.Game.Level.Value++;
            _levelWasStarted = false;
        }

        public static void FailLevel()
        {
            if (!_levelWasStarted)
                return;

            //AdjustManager.Instance.SendLevelLoseEvent(SLS.Data.Game.Level.Value, SLS.Data.Game.LevelTime.Value);
            SLS.Data.Game.LevelTime.Value = 0;

            _levelWasStarted = false;
        }
    }
}