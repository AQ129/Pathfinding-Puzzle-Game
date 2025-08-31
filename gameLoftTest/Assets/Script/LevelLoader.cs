using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private Animator transition;
    public static LevelLoader Instance { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        
    }

    public void LoadScence(int indexScene) 
    {
        StartCoroutine(LoadLevel(indexScene));
    }

    IEnumerator LoadLevel(int indexScene)
    {
        transition.SetTrigger("Start");
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(indexScene);
    }
}
