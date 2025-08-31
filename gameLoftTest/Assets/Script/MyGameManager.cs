using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class MyGameManager : MonoBehaviour
{
    public static MyGameManager Instance { get; private set; }
    public event EventHandler OnStateChanged;
    private enum State
    {
        WaitingToStart,
        CountdownToStart,
        GamePlaying,
        WinGame,
        LoseGame,
    }
    private bool pressToStart;
    [SerializeField]
    private float countToStart = 3f;
    private float playTime;
    [SerializeField]
    private float playTimeMax = 20f;
    private bool isEnding;
    private State state;
    private int score = 0;
    private float timeEnd;
    private float timeEndMax = 2f;
    // Start is called before the first frame update
    void Awake()
    {
        isEnding = false;
        state = State.WaitingToStart;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(state);
        switch(state)
        {
            case State.WaitingToStart:
                AudioManager.instance.MusicSource.Stop();
                bool pointerDown = Input.GetMouseButtonDown(0)
                           || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
                if (pointerDown)
                {
                    state = State.CountdownToStart;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.CountdownToStart:
                if(countToStart == 3f)
                {
                    AudioManager.instance.MusicSource.clip = AudioManager.instance.CountDown;
                    AudioManager.instance.MusicSource.Play();
                }
                countToStart -= Time.deltaTime;
                if(countToStart <= 0)
                {
                    AudioManager.instance.MusicSource.Stop();
                    AudioManager.instance.MusicSource.clip = AudioManager.instance.PlayBackGround;
                    AudioManager.instance.MusicSource.Play();
                    playTime = playTimeMax;
                    state = State.GamePlaying;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GamePlaying:
                if (playTime <= 0 || PlayerManager.Instance.getPlayerHealth() <= 0)
                {
    
                    timeEnd += Time.deltaTime;
                    if (timeEnd >= timeEndMax)
                    {
                        state = State.LoseGame;
                        OnStateChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                else if (isEnding)
                {
                    timeEnd += Time.deltaTime;
                    if (timeEnd >= timeEndMax)
                    {
                        state = State.WinGame;
                        score = Mathf.FloorToInt(playTime) * PlayerManager.Instance.getPlayerHealth();
                        switch (PlayerPrefs.GetInt("CurrentMap"))
                        {
                            case 0:
                                if(score > PlayerPrefs.GetInt("High1"))
                                {
                                    PlayerPrefs.SetInt("High1", score);
                                }
                                break;
                            case 1:
                                if (score > PlayerPrefs.GetInt("High2"))
                                {
                                    PlayerPrefs.SetInt("High2", score);
                                }
                                break;
                            case 2:
                                if (score > PlayerPrefs.GetInt("High3"))
                                {
                                    PlayerPrefs.SetInt("High3", score);
                                }
                                break;
                            case 3:
                                if (score > PlayerPrefs.GetInt("High4"))
                                {
                                    PlayerPrefs.SetInt("High4", score);
                                }
                                break;
                            case 4:
                                if (score > PlayerPrefs.GetInt("High5"))
                                {
                                    PlayerPrefs.SetInt("High5", score);
                                }
                                break;
                            case 5:
                                if (score > PlayerPrefs.GetInt("High6"))
                                {
                                    PlayerPrefs.SetInt("High6", score);
                                }
                                break;
                            case 6:
                                if (score > PlayerPrefs.GetInt("High7"))
                                {
                                    PlayerPrefs.SetInt("High7", score);
                                }
                                break;
                            case 7:
                                if (score > PlayerPrefs.GetInt("High8"))
                                {
                                    PlayerPrefs.SetInt("High8", score);
                                }
                                break;
                            case 8:
                                if (score > PlayerPrefs.GetInt("High9"))
                                {
                                    PlayerPrefs.SetInt("High9", score);
                                }
                                break;
                            case 9:
                                if (score > PlayerPrefs.GetInt("High10"))
                                {
                                    PlayerPrefs.SetInt("High10", score);
                                }
                                break;
                        }


                        OnStateChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                else
                {
                    playTime -= Time.deltaTime;
                }
                break;
            case State.LoseGame:
                AudioManager.instance.MusicSource.Stop();
                timeEnd = 0;
                Time.timeScale = 0f;
                break;
            case State.WinGame:
                AudioManager.instance.MusicSource.Stop();
                timeEnd = 0;
                Time.timeScale = 0f;
                break;
        }
    }

    public bool isGamePlaying()
    {
        return state == State.GamePlaying;
    }

    public void setWinning()
    {
        isEnding = true;
    }

    public bool isCountDownToStart()
    {
        return state == State.CountdownToStart;
    }

    public float getCountToStart()
    {
        return countToStart;
    }

    public float getPlayTimeNormalized()
    {
        return 1 - (playTime / playTimeMax);
    }

    public bool isWaitingToStart()
    {
        return state == State.WaitingToStart;
    }

    public bool isWinning()
    {
        return state == State.WinGame;
    }

    public bool isLosing()
    {
        return state == State.LoseGame;
    }

    public void setRePlay()
    {
        state = State.WaitingToStart;
    }

    public int getScore()
    {
        return score;
    }

    public void enableMap(int i)
    {
        switch (i)
        {
            case 1:
                if(PlayerPrefs.GetInt("HasMap2") == 0)
                {
                    PlayerPrefs.SetInt("HasMap2", 1);
                }
                break;
            case 2:
                if (PlayerPrefs.GetInt("HasMap3") == 0)
                {
                    PlayerPrefs.SetInt("HasMap3", 1);
                }
                break;
            case 3:
                if (PlayerPrefs.GetInt("HasMap4") == 0)
                {
                    PlayerPrefs.SetInt("HasMap4", 1);
                }
                break;
            case 4:
                if (PlayerPrefs.GetInt("HasMap5") == 0)
                {
                    PlayerPrefs.SetInt("HasMap5", 1);
                }
                break;
            case 5:
                if (PlayerPrefs.GetInt("HasMap6") == 0)
                {
                    PlayerPrefs.SetInt("HasMap6", 1);
                }
                break;
            case 6:
                if (PlayerPrefs.GetInt("HasMap7") == 0)
                {
                    PlayerPrefs.SetInt("HasMap7", 1);
                }
                break;
            case 7:
                if (PlayerPrefs.GetInt("HasMap8") == 0)
                {
                    PlayerPrefs.SetInt("HasMap8", 1);
                }
                break;
            case 8:
                if (PlayerPrefs.GetInt("HasMap9") == 0)
                {
                    PlayerPrefs.SetInt("HasMap9", 1);
                }
                break;
            case 9:
                if (PlayerPrefs.GetInt("HasMap2") == 0)
                {
                    PlayerPrefs.SetInt("HasMap2", 1);
                }
                break;
        }
    }
}
