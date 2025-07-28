using UnityEngine;
using UnityEngine.UI;

public class AddFishButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMPro.TextMeshProUGUI textPrice;

    private void Start()
    {
        button.onClick.AddListener(() => AddCharacterLV1());
        SetText();
    }

    private void AddCharacterLV1()
    {
        if (SLS.Data.Game.Coins.Value < SLS.Data.Game.FishPrice.Value) return;
        if (!MergeField.Instance.CheckPlaces()) return;

        SLS.Data.Game.Coins.Value -= SLS.Data.Game.FishPrice.Value;

        int oldPrice = SLS.Data.Game.FishPrice.Value;
        int newPrice = oldPrice + 25;//(int)(oldPrice * 1.8f);

        SLS.Data.Game.FishPrice.Value = newPrice;

        SLS.Data.Game.AddFishLV.Value++;
        SetText();
        MergeField.Instance.AddCharacter(0);
    }

    private void SetText()
    {
        textPrice.text = SLS.Data.Game.FishPrice.Value.ToString() + " $";
    }
}
