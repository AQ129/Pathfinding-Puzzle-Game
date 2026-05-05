using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CountDownToStartUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI countDownText;
    // Start is called before the first frame update
    void Start()
    {
        MyGameManager.Instance.OnStateChanged += MyGameManager_OnStateChanged;
        gameObject.SetActive(false);
    }

    private void MyGameManager_OnStateChanged(object sender, System.EventArgs e)
    {
        if (MyGameManager.Instance.isCountDownToStart())
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        countDownText.text = Mathf.Ceil(MyGameManager.Instance.getCountToStart()).ToString();
    }
}
