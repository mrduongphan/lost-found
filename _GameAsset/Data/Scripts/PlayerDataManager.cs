using System.Collections.Generic;
using Helper;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

namespace Asset.Scripts.Controller
{
    public class PlayerDataManager : MonoBehaviour
    {
        private DataPlayer _dataPlayer;
        public DataPlayer DataPlayer { get { return _dataPlayer; } set { _dataPlayer = value; } }
        public int LevelOder { get { return _dataPlayer.LevelCurrentOder; } set { _dataPlayer.LevelCurrentOder = value; } }
        public bool isFirstOpenGame { get { return _dataPlayer.isFirstOpen; } set { _dataPlayer.isFirstOpen = value; } }
        public int CoinFish { get { return _dataPlayer.Coin; } set { _dataPlayer.Coin = value; } }
        public int LevelLastComplete { get { return _dataPlayer.LevelLastComplete; } set { _dataPlayer.LevelLastComplete = value; } }
        public int LevelTop { get { return _dataPlayer.LevelTop; } set { _dataPlayer.LevelTop = value; } }
        public int AdsOpenShown { get { return _dataPlayer.AdsOpenShown; } set { _dataPlayer.AdsOpenShown = value; } }
        public int AdsInterShown { get { return _dataPlayer.AdsInterShown; } set { _dataPlayer.AdsInterShown = value; } }
        public int AdsRewardShown { get { return _dataPlayer.AdsRewardShown; } set { _dataPlayer.AdsRewardShown = value; } }
        public bool isPlaySound { get { return _dataPlayer.isSound; } set { _dataPlayer.isSound = value; } }//Sound Effect
        public bool isPlayMusic { get { return _dataPlayer.isMusic; } set { _dataPlayer.isMusic = value; } }//Sound background
        public bool isVibrator { get { return _dataPlayer.isVibrator; } set { _dataPlayer.isVibrator = value; } }//Vibrator Effect
        public string nameMusic { get { return _dataPlayer.soundNameBackGround; } set { _dataPlayer.soundNameBackGround = value; } }// Name Sound Background
        public bool NoAds { get { return _dataPlayer.noAds; } set { _dataPlayer.noAds = value; } }
        public int  Checkpoint { get { return _dataPlayer.checkpoint; } set { _dataPlayer.checkpoint = value; } }
        public int  AbTestVersion { get { return _dataPlayer.ABTestVariant; } set { _dataPlayer.ABTestVariant = value; } }
        public string  firstAppVersion { get { return _dataPlayer.FirstAppVersion; } set { _dataPlayer.FirstAppVersion = value; } }
        
        public bool ignoreAdsOpen;
       
        public List<int> itemBlack {get { return _dataPlayer.itemsBlackMarket; } set { _dataPlayer.itemsBlackMarket = value; }}
        public int TotalSellBlackMarket {get { return _dataPlayer.TotalSellBlackMarket; } set { _dataPlayer.TotalSellBlackMarket = value; }}
        public bool CheckInMarket {get { return _dataPlayer.CheckInMarket; } set { _dataPlayer.CheckInMarket = value; }}
        
        public bool CheckInShop { get { return _dataPlayer.CheckInShop; } set { _dataPlayer.CheckInShop = value; } }
        public bool CheckInSecurity { get { return _dataPlayer.CheckInSecurity; } set { _dataPlayer.CheckInSecurity = value; } }
        public List<ItemSellData> itemSell {get{return _dataPlayer.itemsPendingSell; } set { _dataPlayer.itemsPendingSell = value; }}

        public int itemRemove;
        [Button]
        public void RemoveItemSell()
        {
            if (_dataPlayer.itemsPendingSell.Count > 0)
            {
                _dataPlayer.itemsPendingSell.RemoveAt(itemRemove);
            }
        }
        public bool TutorialCompleted {get { return _dataPlayer.TutorialCompleted; } set { _dataPlayer.TutorialCompleted = value; }}
        public string SceneToLoad {get { return _dataPlayer.SceneToLoad; } set{ _dataPlayer.SceneToLoad = value; }}
        public bool IsRewardADS {get { return _dataPlayer._isRewardADS && PlayerPrefs.GetInt("Day",0)>=3; } set { _dataPlayer._isRewardADS= value; }}
        public void OnStart()
        {
            DataPlayer dataPlayer = SaveSystemGame.LoadDataPlayer();
            if (dataPlayer != null)
                _dataPlayer = dataPlayer;
            else
            {
                ignoreAdsOpen = true;
                _dataPlayer = new DataPlayer();
                firstAppVersion = Application.version;
            }
        }

        public void SaveData()
        {
            SaveSystemGame.SaveData(_dataPlayer);
        }
        public void AddItemToBlackMarket(int itemID)
        {
            if (!itemBlack.Contains(itemID))
            {
                itemBlack.Add(itemID);
                GameManager.Instance.RemoveItemInActiveItem(itemID);
            }
        }
        
        public void AddItemSell(ItemSellData itemSellData)
        {
            bool exists = itemSell.Exists(item => item.itemID == itemSellData.itemID);
            if (!exists)
            {
                itemSell.Add(itemSellData);
            }
        }

    }
}