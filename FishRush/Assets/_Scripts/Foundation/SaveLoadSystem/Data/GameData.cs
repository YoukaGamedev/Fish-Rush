using System;

[Serializable]
public class GameData
{
    public StoredValue<int> Level;
    public StoredValue<int> LevelMax;
    public StoredValue<int> Coins;
    public StoredValue<int> SESSION_LEVEL_PREFS_KEY;
    public StoredValue<int> LevelTime;
    public StoredValue<float> Result;
    public StoredValue<int> FishCount;
    public StoredValue<int> MaxFishLevel;
    public StoredValue<int> FishBuyVal;
    public StoredValue<int> AddIncomeLV;
    public StoredValue<int> IncomePrice;
    public StoredValue<int> AddFishLV;
    public StoredValue<int> FishPrice;

    public Fish[] fishes;
    [Serializable]
    public class Fish
    {
        public StoredValue<int> FishLv = new StoredValue<int>(0);
    }

    public GameData()
    {
        IncomePrice = new StoredValue<int>(60);
        AddIncomeLV = new StoredValue<int>(1);
        FishPrice = new StoredValue<int>(50);
        AddFishLV = new StoredValue<int>(1);
        FishBuyVal = new StoredValue<int>(20);
        MaxFishLevel = new StoredValue<int>(1);
        LevelMax = new StoredValue<int>(0);
        Level = new StoredValue<int>(1);
        Coins = new StoredValue<int>(0);
        LevelTime = new StoredValue<int>(0);
        Result = new StoredValue<float>(0);
        SESSION_LEVEL_PREFS_KEY = new StoredValue<int>(0);
        FishCount = new StoredValue<int>(1);
        fishes = new Fish[100];
    }
}