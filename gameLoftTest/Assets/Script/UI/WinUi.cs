using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class WinUi : MonoBehaviour
{
    [SerializeField] Image[] bronkenStart;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI highScore1;
    [SerializeField] Button PreBtn;
    [SerializeField] Button NextBtn;

    void OnEnable()
    {
        if(PlayerManager.Instance != null)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.Win);
            if (PlayerManager.Instance.getPlayerHealth() > 2)
            {
                bronkenStart[0].gameObject.SetActive(false);
                bronkenStart[1].gameObject.SetActive(false);
            }
            else if (PlayerManager.Instance.getPlayerHealth() > 1)
            {
                bronkenStart[0].gameObject.SetActive(false);
            }
            scoreText.text = MyGameManager.Instance.getScore().ToString();
            if (PlayerPrefs.GetInt("CurrentMap") < 9 && PlayerPrefs.GetInt("CurrentMap") > 0)
            {
                NextBtn.interactable = true;
                PreBtn.interactable = true;
            }
            else if(PlayerPrefs.GetInt("CurrentMap") >= 9)
            {
                NextBtn.interactable = false;
                PreBtn.interactable = true;
            }
            else
            {
                NextBtn.interactable = true;
                PreBtn.interactable = false;
            }
            switch (PlayerPrefs.GetInt("CurrentMap"))
            {
                case 0:
                    highScore1.text = PlayerPrefs.GetInt("High1").ToString();
                    break;
                case 1:
                    highScore1.text = PlayerPrefs.GetInt("High2").ToString();
                    break;
                case 2:
                    highScore1.text = PlayerPrefs.GetInt("High3").ToString();
                    break;
                case 3:
                    highScore1.text = PlayerPrefs.GetInt("High4").ToString();
                    break;
                case 4:
                    highScore1.text = PlayerPrefs.GetInt("High5").ToString();
                    break;
                case 5:
                    highScore1.text = PlayerPrefs.GetInt("High6").ToString();
                    break;
                case 6:
                    highScore1.text = PlayerPrefs.GetInt("High7").ToString();
                    break;
                case 7:
                    highScore1.text = PlayerPrefs.GetInt("High8").ToString();
                    break;
                case 8:
                    highScore1.text = PlayerPrefs.GetInt("High9").ToString();
                    break;
                case 9:
                    highScore1.text = PlayerPrefs.GetInt("High10").ToString();
                    break;
            }
        }
    }

    public void LoadMenuScene()
    {
        BtnOnClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
        MyGameManager.Instance.setRePlay();
    }

    public void Replay()
    {
        BtnOnClick();
        Time.timeScale = 1.0f;
        MyGameManager.Instance.setRePlay();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextMap()
    {
        BtnOnClick();
        PlayerPrefs.SetInt("CurrentMap", PlayerPrefs.GetInt("CurrentMap") + 1);
        MyGameManager.Instance.enableMap(PlayerPrefs.GetInt("CurrentMap"));
        PlayerPrefs.Save();
        Time.timeScale = 1.0f;
        MyGameManager.Instance.setRePlay();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PrevMap() 
    {
        BtnOnClick();
        PlayerPrefs.SetInt("CurrentMap", PlayerPrefs.GetInt("CurrentMap")-1);
        PlayerPrefs.Save();
        Time.timeScale = 1.0f;
        MyGameManager.Instance.setRePlay();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void BtnOnClick()
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.ClickSound);
    }
}
