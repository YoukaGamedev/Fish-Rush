using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class LevelUI : BaseUIBehaviour
    {
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private string levelFormat = "Level {0}";
        [SerializeField] private Button restartButton;

        public static LevelUI Instance;

        protected override void Init()
        {
            Instance = this;
            restartButton.onClick.AddListener(OnRestartButtonClicked);
            GameC.Instance.OnLevelLoaded += OnLevelLoaded;
            GameC.Instance.OnLevelStartLoading += OnLevelStartLoading;
        }

        private void OnLevelLoaded(int levelNumber)
        {
            if (SLS.Data.Game.Level.Value > 1) levelText.SetInactive();

            restartButton.interactable = true;
            SetLevel(levelNumber);
        }

        private void OnLevelStartLoading(int levelNumber)
        {
            restartButton.interactable = false;
        }

        private void SetLevel(int levelNumber)
        {
            levelText.text = string.Format(levelFormat, levelNumber);
        }

        private void OnRestartButtonClicked()
        {
            GameC.Instance.RestartLevel();
        }

        public void ActivateText()
        {
            levelText.SetActive();
        }
    }
}