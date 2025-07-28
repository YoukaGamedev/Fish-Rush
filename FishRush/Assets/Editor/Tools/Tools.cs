using UnityEditor;

public static class Tools
{
    [MenuItem("Tools/Clear Level Data")]
    public static void ClearLevelData()
    {
        var saveLoad = new SaveLoadSystem();
        saveLoad.Data.Game.Level.Value = 1;
    }

    [MenuItem("Tools/Clear Coins Data")]
    public static void ClearCoinslData()
    {
        var saveLoad = new SaveLoadSystem();
        saveLoad.Data.Game.Coins.Value = 0;
    }
}