using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

[Serializable]
public class DataPlayer
{
    public string AppVersion;
    public int Coin = 0;

    public int LevelCurrentOder = 1;
    public int LevelLastComplete = 1;
    public int LevelTop = 1;
    public int AdsOpenShown = 0;
    public int AdsInterShown = 0;
    public int AdsRewardShown = 0;
    public string IsCurrentVersion;
    public bool isSound = true;
    public bool isMusic = true;
    public bool isVibrator = true;
    public bool isFirstOpen = false;
    public int checkpoint;
    public string soundNameBackGround;
    public bool noAds;
    public int ABTestVariant;
    public string FirstAppVersion;

    //BlackMarket

    public List<int> itemsBlackMarket = new List<int>();
    public List<ItemSellData> itemsPendingSell = new List<ItemSellData>();
    public int TotalSellBlackMarket;
    public bool CheckInMarket;
    public bool CheckInShop;
    public bool CheckInSecurity;
    public bool TutorialCompleted;
    public string SceneToLoad;
    public bool _isRewardADS;
}
