using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectMapUI : MonoBehaviour
{
    [SerializeField] private Button map2Btn;
    [SerializeField] private Button map3Btn;
    [SerializeField] private Button map4Btn;
    [SerializeField] private Button map5Btn;
    [SerializeField] private Button map6Btn;
    [SerializeField] private Button map7Btn;
    [SerializeField] private Button map8Btn;
    [SerializeField] private Button map9Btn;
    [SerializeField] private Button map10Btn;
    // Start is called before the first frame update
    void OnEnable()
    {
        if(PlayerPrefs.GetInt("HasMap2") == 0)
        {
            map2Btn.interactable = false;
        }
        else
        {
            map2Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap3") == 0)
        {
            map3Btn.interactable = false;
        }
        else
        {
            map3Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap4") == 0)
        {
            map4Btn.interactable = false;
        }
        else
        {
            map4Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap5") == 0)
        {
            map5Btn.interactable = false;
        }
        else
        {
            map5Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap6") == 0)
        {
            map6Btn.interactable = false;
        }
        else
        {
            map6Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap7") == 0)
        {
            map7Btn.interactable = false;
        }
        else
        {
            map7Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap8") == 0)
        {
            map8Btn.interactable = false;
        }
        else
        {
            map8Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap9") == 0)
        {
            map9Btn.interactable = false;
        }
        else
        {
            map9Btn.interactable = true;
        }
        if (PlayerPrefs.GetInt("HasMap10") == 0)
        {
            map10Btn.interactable = false;
        }
        else
        {
            map10Btn.interactable = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadMap1()
    {
        PlayerPrefs.SetInt("CurrentMap", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void LoadMap2()
    {
        if(PlayerPrefs.GetInt("HasMap2") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 1);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        

    }
    public void LoadMap3()
    {
        if(PlayerPrefs.GetInt("HasMap3") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 2);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadMap4()
    {
        if(PlayerPrefs.GetInt("HasMap4") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 3);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadMap5()
    {
        if (PlayerPrefs.GetInt("HasMap5") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 4);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadMap6()
    {
        if (PlayerPrefs.GetInt("HasMap6") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 5);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadMap7()
    {
        if (PlayerPrefs.GetInt("HasMap7") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 6);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadMap8()
    {
        if (PlayerPrefs.GetInt("HasMap8") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 7);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadMap9()
    {
        if (PlayerPrefs.GetInt("HasMap9") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 8);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

    }
    public void LoadMap10()
    {
        if (PlayerPrefs.GetInt("HasMap10") == 1)
        {
            PlayerPrefs.SetInt("CurrentMap", 9);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
