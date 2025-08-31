using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    public static bool gameIsPaused = false;
    [SerializeField] private GameObject pauseUI;
    [SerializeField] private Button ResumeBtn;
    [SerializeField] private Button PauseBtn;
    private AudioSource pauseUISource;
    // Start is called before the first frame update
    void Start()
    {
        pauseUISource = GetComponent<AudioSource>();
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
        AudioManager.instance.MusicSource.UnPause();
        pauseUI.SetActive(false);
        gameIsPaused = false;
        pauseUISource.Stop();
        PauseBtn.gameObject.SetActive(true);
        ResumeBtn.gameObject.SetActive(false);
    }

    public void Pause() 
    {
        Time.timeScale = 0f;
        AudioManager.instance.MusicSource.Pause();
        pauseUI.SetActive(true);
        gameIsPaused = true;
        pauseUISource.Play();
        PauseBtn.gameObject.SetActive(false);
        ResumeBtn.gameObject.SetActive(true);
    }

    public void Replay()
    {
        Resume();
        BtnOnClick();
        MyGameManager.Instance.setRePlay();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMenuScene()
    {
        Resume();
        BtnOnClick();
        SceneManager.LoadScene(0);
        MyGameManager.Instance.setRePlay();
    }

    public void Options()
    {

    }

    public void BtnOnClick()
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.ClickSound);
    }

}
