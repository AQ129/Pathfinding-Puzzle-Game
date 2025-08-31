using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndUI : MonoBehaviour
{
    [SerializeField] GameObject winUI;
    [SerializeField] GameObject loseUI;
    // Start is called before the first frame update
    private void Awake()
    {
        winUI.SetActive(false);
        loseUI.SetActive(false);
    }
    void Start()
    {
        MyGameManager.Instance.OnStateChanged += MyGameManager_OnStateChanged;
    }

    private void MyGameManager_OnStateChanged(object sender, System.EventArgs e)
    {
        if (MyGameManager.Instance.isWinning())
        {
            winUI.SetActive(true);
        }
        else if (MyGameManager.Instance.isLosing())
        {
            loseUI.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BtnOnClick()
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.ClickSound);
    }
}
