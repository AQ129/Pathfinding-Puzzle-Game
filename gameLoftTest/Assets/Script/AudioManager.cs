using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[DefaultExecutionOrder(-100)]
public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sFXSource;
    [SerializeField] AudioClip menuBackground;
    [SerializeField] AudioClip pauseBackground;
    [SerializeField] AudioClip playBackGround;
    [SerializeField] AudioClip win;
    [SerializeField] AudioClip lose;
    [SerializeField] AudioClip collide;
    [SerializeField] AudioClip footstep;
    [SerializeField] AudioClip clickSound;
    [SerializeField] AudioClip countDown;
    public static AudioManager instance {  get; private set; }
    public AudioSource MusicSource { get => musicSource; set => musicSource = value; }
    public AudioSource SFXSource { get => sFXSource; set => sFXSource = value; }
    public AudioClip MenuBackground { get => menuBackground; set => menuBackground = value; }
    public AudioClip PauseBackground { get => pauseBackground; set => pauseBackground = value; }
    public AudioClip PlayBackGround { get => playBackGround; set => playBackGround = value; }
    public AudioClip Win { get => win; set => win = value; }
    public AudioClip Lose { get => lose; set => lose = value; }
    public AudioClip Collide { get => collide; set => collide = value; }
    public AudioClip Footstep { get => footstep; set => footstep = value; }
    public AudioClip ClickSound { get => clickSound; set => clickSound = value; }
    public AudioClip CountDown { get => countDown; set => countDown = value; }

    // Start is called before the first frame update
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

    void Start()
    {
        //MusicSource.clip = MenuBackground;
        //MusicSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
