using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private Animator animator;
    private const string IS_WALKING = "IsWalking";
    private const string IS_ATTACKING = "IsAttacking";
    private const string IS_ENDING = "IsEnding";
    private bool isAttacking = false;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (PlayerManager.Instance.getPlayerHealth() <=0 )
        {
            setEnding(true);
        }
    }

    public void setWalking(bool isWalking)
    {
        animator.SetBool(IS_WALKING, isWalking);
    }
    public void setAttacking(bool isAttacking)
    {
        this.isAttacking = isAttacking;
        animator.SetBool(IS_ATTACKING, isAttacking);
    }

    public bool getIsAttacking()
    {
        return isAttacking;
    }

    public void setEnding(bool isEnding)
    {
        animator.SetBool(IS_ENDING, isEnding);
    }
}
