using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class WinUI : BaseEndScreenUI
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private TMPro.TextMeshProUGUI coinsText;

        protected override void Init()
        {
            base.Init();
            continueButton.onClick.AddListener(OnContinueButtonClicked);
        }

        public override void Show()
        {
            base.Show();
            int coinVal = 150 * SLS.Data.Game.Level.Value + 25 * SLS.Data.Game.AddIncomeLV.Value;
            coinsText.text = "+" + coinVal.ToString() + " $";
            SLS.Data.Game.Coins.Value += coinVal;
            SetButtonInteractible(continueButton, true);
        }

        public override void Hide()
        {
            base.Hide();
            SetButtonInteractible(continueButton, false);
        }

        private void OnContinueButtonClicked()
        {
            Hide();
            GameC.Instance.NextLevel();
        }
    }
}