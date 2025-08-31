using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ClickToStartUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI clickToStartText;
    // Start is called before the first frame update
    void Start()
    {
        MyGameManager.Instance.OnStateChanged += MyGameManager_OnStateChanged;
    }

    private void MyGameManager_OnStateChanged(object sender, System.EventArgs e)
    {
        if (!MyGameManager.Instance.isWaitingToStart())
        {
            clickToStartText.gameObject.SetActive(false);
        }
        else
        {
            clickToStartText.gameObject.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
    
    }
}
