using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartAnimator : MonoBehaviour
{
    private Animator animator;
    private const string IS_WALKING = "IsWalking";
    private const string IS_DAMAGING1 = "IsDamaging1";
    private const string IS_DAMAGING2 = "IsDamaging2";
    private const string IS_DAMAGING3 = "IsDamaging3";
    private const string IS_ENDING = "IsEnding";
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setWalking(bool isWalking)
    {
        animator.SetBool(IS_WALKING, isWalking);
    }

    public void setDamaging(bool isDamaging, int playerHealth) 
    {
        if (playerHealth == 3)
        {
            animator.SetBool(IS_DAMAGING1, isDamaging);
        }
        else if (playerHealth == 2)
        {
            animator.SetBool(IS_DAMAGING2, isDamaging);
        }
        else if (playerHealth == 1)
        {
            animator.SetBool(IS_DAMAGING3, isDamaging);
        }
    }

    public void setEnding(bool isEnding) 
    {
        animator.SetBool(IS_ENDING, isEnding);
    }
}
