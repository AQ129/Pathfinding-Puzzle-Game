using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndAnimator : MonoBehaviour
{
    private Animator animator;
    private const string IS_ENDING = "IsEnding";
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void setEnding(bool isEnding)
    {
        animator.SetBool(IS_ENDING, isEnding);
    }
}
