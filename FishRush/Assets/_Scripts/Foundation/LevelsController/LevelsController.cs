using System;
using UnityEngine;

public class LevelsController : MonoSingleton<LevelsController>
{
    [SerializeField]
    private int levelOffset;

    private ILevelProvider levelProvider;

    public int LevelsCount => levelProvider != null ? levelProvider.LevelsCount : 0;

    public event Action OnLevelLoadingStart;
    public event Action OnLevelLoaded;

    private void OnValidate()
    {
        if (levelProvider == null)
            levelProvider = GetComponent<ILevelProvider>();

        levelOffset = Mathf.Clamp(levelOffset, 0, levelProvider.LevelsCount - 1);
    }

    protected override void Awake()
    {
        base.Awake();

        levelProvider = GetComponent<ILevelProvider>();

        if (levelProvider == null)
            Debug.LogWarning("Провайдер не выбран! Так это не работает", this);

        levelProvider.OnLevelLoaded += TriggerEvent;
    }

    private void Start()
    {
        GameC.Instance.OnLevelStartLoading += LoadLevel;
    }

    private void TriggerEvent()
    {
        OnLevelLoaded?.Invoke();
    }

    private void LoadLevel(int levelNumber)
    {
        OnLevelLoadingStart?.Invoke();
        levelProvider?.LoadLevel(AdjustLevelNumber(levelNumber));
    }

    private int AdjustLevelNumber(int levelNumber)
    {
        if (levelNumber > levelProvider.LevelsCount && levelOffset > 0)
        {
            levelNumber = (levelNumber - levelOffset) % (levelProvider.LevelsCount - levelOffset);
            levelNumber = levelNumber != 0 ? levelNumber + levelOffset : levelProvider.LevelsCount;
        }
        else
        {
            levelNumber %= levelProvider.LevelsCount;
            levelNumber = levelNumber != 0 ? levelNumber : levelProvider.LevelsCount;
        }
        return levelNumber;
    }

    private void Reload()
    {
        OnLevelLoadingStart?.Invoke();
        levelProvider?.Reload();
    }
}