using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
#if IAP
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#endif
public class PanelNoADS : MonoBehaviour
{
   public TMP_Text txtPrice;
   public GameObject ButtonNoAds;
   public GameObject ButtonBuy;
   public PopupAnimator popupReward;
   public PopupAnimator popupError;
   public TMP_Text MoneyRewardText;
   void Start()
   {
      if (GameLauncher.Instance.PlayerDataManager.NoAds)
      {
         ButtonNoAds.SetActive(false);
         ButtonBuy.SetActive(false);
      }
      else
      {
         ButtonNoAds.SetActive(true);
         ButtonBuy.SetActive(true);
      }
   }
#if IAP
   public void OnProductFetch(Product product)
   {
      txtPrice.text = "$" + product.metadata.localizedPrice.ToString("0.00");
   }

   public void OnPurchaseComplete(Product product)
   {
      Debug.Log("da mua");
      GameLauncher.Instance.PlayerDataManager.NoAds = true;
      ButtonNoAds.SetActive(false);
      ButtonBuy.SetActive(false);
      GameManager.Instance.UpdateMoney(2500);
      PlayerPrefs.SetInt("Money", PlayerPrefs.GetInt("Money", 0) + 2500);
      MoneyRewardText.text = "Congratulation! You earned 2500$.";
      popupReward.Show();
   }

   public void OnPurchaseFailed(Product product, PurchaseFailureDescription purchaseFailureDescription)
   {
      popupError.Show();
   }
#endif
}
