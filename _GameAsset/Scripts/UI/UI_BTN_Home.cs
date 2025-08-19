using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using JunAkin.UI;
using DG.Tweening;
public class UI_BTN_Home : MonoBehaviour
{
    public GameObject uiHome;

    public GameObject uiPanel;
    //public string mainMenuSceneName = "sence_main";
    public void PauseGame()
    {
        Time.timeScale = 0;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
    }

    public void RestartGame()
    {

        //Time.timeScale = 1;
        string path = Application.persistentDataPath + "/itemPositions.json";
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        GameLauncher.Instance.PlayerDataManager.itemBlack.Clear();
        GameLauncher.Instance.PlayerDataManager.itemSell.Clear();
        GameLauncher.Instance.PlayerDataManager.TotalSellBlackMarket = 0;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        PlayerPrefs.DeleteKey("Money");
        PlayerPrefs.DeleteKey("Day");
        PlayerPrefs.DeleteKey("item");
        PlayerPrefs.DeleteAll();
        // PlayerPrefs.SetInt("isActiveHome", 1);
        PlayerPrefs.Save();

    }
    public void TryAgain()
    {
        if (PlayerPrefs.GetInt("Money") < 0)
        {
            PlayerPrefs.SetInt("Money", 0);
        }
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }

    public void ContinueGame()
    {
        SDKCaller.I.RewardSubscribe(RewardContinue);
        SDKCaller.I.ShowRewardedAds();
        
    }
    public void RewardContinue()
    {
        if (PlayerData.Money <= 0)
            PlayerData.Money = 0;
        UIManager.Instance.UpdateMoneyText();
        if (PlayerPrefs.GetInt("HasFan", 0) == 1 && GameManager.Instance.thermometerValue >= 20)
        {
            GameManager.Instance.thermometerValue = 0;
            GameManager.Instance.UpdateThermometer();
        }
        else
        if (PlayerPrefs.GetInt("HasFan", 0) == 0 && GameManager.Instance.thermometerValue >= 10)
        {
            GameManager.Instance.thermometerValue = 0;
            GameManager.Instance.UpdateThermometer();
        }
    }
    public void QuitGame()
    {
        //SceneManager.LoadScene(mainMenuSceneName);

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif


    }
    public void Toggle()
    {
        if (uiPanel != null)
        {
            var rectTransform = uiPanel.GetComponent<RectTransform>();
            if (!uiPanel.activeSelf)
            {
                uiPanel.SetActive(true);
                var anim = new Anim(Anim.AnimationType.Out);
                anim.scale.enabled = true;
                anim.scale.scale = Vector3.one;

                // Animate scale from (0.5, 0.5, 0.5) to (1, 1, 1)
                UIAnimator.Scale(
                    rectTransform,
                    Vector3.zero, // target scale
                    anim,
                    null,
                    null,
                    false,
                    true
                );
            }
            else
            {
                var anim = new Anim(Anim.AnimationType.Out);
                anim.scale.enabled = true;
                anim.scale.scale = Vector3.zero;

                UIAnimator.Scale(
                    rectTransform,
                    Vector3.one, // target scale
                    anim,
                    null, // onComplete
                    () => { uiPanel.SetActive(false); },
                    false,
                    true
                );
            }
        }
    }
}
