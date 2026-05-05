using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button ContinueBtn;

    // Start is called before the first frame update
    void OnEnable()
    {
        if (!PlayerPrefs.HasKey("HasMap2"))
        {
            ContinueBtn.interactable = false;
        }
        else if(PlayerPrefs.GetInt("HasMap2") == 0)
        {
            ContinueBtn.interactable = false;
        }
        else
        {
            ContinueBtn.interactable = true;
        }
        AudioManager.instance.MusicSource.clip = AudioManager.instance.MenuBackground;
        AudioManager.instance.MusicSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResetPlayerPrefsHasMap()
    {
        PlayerPrefs.SetInt("CurrentMap", 0);
        PlayerPrefs.SetInt("HasMap2", 0);
        PlayerPrefs.SetInt("HasMap3", 0);
        PlayerPrefs.SetInt("HasMap4", 0);
        PlayerPrefs.SetInt("HasMap5", 0);
        PlayerPrefs.SetInt("HasMap6", 0);
        PlayerPrefs.SetInt("HasMap7", 0);
        PlayerPrefs.SetInt("HasMap8", 0);
        PlayerPrefs.SetInt("HasMap9", 0);
        PlayerPrefs.SetInt("HasMap10", 0);
    }

    public void ResetPlayerHighScore()
    {
        PlayerPrefs.SetInt("High1", 0);
        PlayerPrefs.SetInt("High2", 0);
        PlayerPrefs.SetInt("High3", 0);
        PlayerPrefs.SetInt("High4", 0);
        PlayerPrefs.SetInt("High5", 0);
        PlayerPrefs.SetInt("High6", 0);
        PlayerPrefs.SetInt("High7", 0);
        PlayerPrefs.SetInt("High8", 0);
        PlayerPrefs.SetInt("High9", 0);
        PlayerPrefs.SetInt("High10", 0);
    }

    public void NewGame() 
    {
        BtnOnClick();
        ResetPlayerPrefsHasMap();
        ResetPlayerHighScore();
        PlayerPrefs.Save();
        //LevelLoader.Instance.LoadScence(SceneManager.GetActiveScene().buildIndex + 1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Continue()
    {
        BtnOnClick();
        if (!PlayerPrefs.HasKey("CurrentMap"))
        {
            PlayerPrefs.SetInt("CurrentMap", 0);
            PlayerPrefs.Save();
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        BtnOnClick();
        Application.Quit();
    }

    public void BtnOnClick()
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.ClickSound);
    }

}
