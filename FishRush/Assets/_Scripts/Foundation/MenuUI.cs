using UI;
using UnityEngine;

public class MenuUI : MonoSingleton<MenuUI>
{
    [SerializeField] private WinUI winUI;
    [SerializeField] private LoseUI loseUI;
    [SerializeField] private LevelUI levelUI;
    public GameObject startPanel;

    private void Start()
    {
        GameC.Instance.OnInitComplite += Init;
        LevelsController.Instance.OnLevelLoaded += OnLevelLoaded;
    }

    public void Init()
    {
        GameC.Instance.OnLevelEnd += OnLevelEnd;
    }

    public void OnLevelEnd(bool playerWon)
    {
        if (playerWon)
            winUI.Show();
        else
            loseUI.Show();
    }

    public void LevelStart()
    {
        levelUI.SetInactive();
        GameC.Instance.LeveStart();
    }

    private void OnLevelLoaded()
    {
        //startPanel.SetActive();
        levelUI.SetActive();
    }
}