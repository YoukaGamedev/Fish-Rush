using UnityEngine;
using UnityEngine.UI;

public class AddIncomeButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMPro.TextMeshProUGUI textPrice;

    private void Start()
    {
        button.onClick.AddListener(() => AddIncome());
        SetText();
    }

    private void AddIncome()
    {
        if (SLS.Data.Game.Coins.Value < SLS.Data.Game.IncomePrice.Value) return;

        SLS.Data.Game.Coins.Value -= SLS.Data.Game.IncomePrice.Value;

        int oldPrice = SLS.Data.Game.IncomePrice.Value;
        int newPrice = (int)(oldPrice * 1.2f);

        SLS.Data.Game.IncomePrice.Value = newPrice;
        SLS.Data.Game.AddIncomeLV.Value++;
        SetText();
    }

    private void SetText()
    {
        textPrice.text = SLS.Data.Game.IncomePrice.Value.ToString() + " $";
    }

}
