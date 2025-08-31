using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUI : MonoBehaviour
{
    public static bool gameIsPaused = false;
    [SerializeField] private GameObject pauseUI;
    // Start is called before the first frame update
    void Start()
    {
        pauseUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            if (gameIsPaused) 
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        pauseUI.SetActive(false);
        gameIsPaused = false;
    }

    public void Pause() 
    {
        Time.timeScale = 0f;
        pauseUI.SetActive(true);
        gameIsPaused = true;
    }

    public void Replay()
    {
        Resume();
        MyGameManager.Instance.setRePlay();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMenuScene()
    {
        Resume();
        SceneManager.LoadScene(0);
        MyGameManager.Instance.setRePlay();
    }

    public void Options()
    {

    }

}
