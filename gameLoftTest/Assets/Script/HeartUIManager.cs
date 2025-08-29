using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HeartUIManager : MonoBehaviour
{
    [SerializeField] private Image[] heart;
    [SerializeField] private Image[] brokenHeart;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < brokenHeart.Length; i++)
        {
            brokenHeart[i].enabled = false;
        }
        PlayerManager.Instance.OnHealthChanged += HeartUI_OnHealthChanged; ;
    }

    private void HeartUI_OnHealthChanged(object sender, PlayerManager.OnHealthChangedEventHandler e)
    {
        heart[e.health].enabled = false;
        brokenHeart[e.health].enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
