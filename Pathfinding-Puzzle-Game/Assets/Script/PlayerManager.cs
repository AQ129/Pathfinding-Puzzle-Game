using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private int PlayerHealth = 3;
    private int indexOfEnemyLayer;
    private int indexOfWallLayer;
    private int indexOfEndLayer;
    private Move move; 
    private StartAnimator startAnimator;
    private bool triggerLocked = false;
    private EnemyAnimator enemyAnimator;
    private EndAnimator endAnimator;
    private bool isEnd = false;
    public class OnHealthChangedEventHandler : EventArgs
    {
        public int health;
    }
    public event EventHandler<OnHealthChangedEventHandler> OnHealthChanged;
    // Start is called before the first frame update

    public static PlayerManager Instance {  get; private set; }

    void Start()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        startAnimator = GetComponent<StartAnimator>();
        move = GetComponent<Move>();
        indexOfWallLayer = LayerMask.NameToLayer("Wall");
        indexOfEnemyLayer = LayerMask.NameToLayer("Enemy");
        indexOfEndLayer = LayerMask.NameToLayer("End");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool getTriggerLocked()
    {
        return triggerLocked;
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == indexOfWallLayer && triggerLocked !=true)
        {
            triggerLocked = true;
            other.gameObject.SetActive(false);
            deleteWallInGrid(other.gameObject.transform.position);
            takeDamaged();
        }
        if (other.gameObject.layer == indexOfEnemyLayer && triggerLocked != true) 
        {
            triggerLocked = true;
            enemyAnimator = other.gameObject.GetComponent<EnemyAnimator>();
            enemyAnimator.setAttacking(true);
            takeDamaged();
        }
        if (other.gameObject.layer == indexOfEndLayer && triggerLocked != true)
        {
            endAnimator = other.gameObject.GetComponent<EndAnimator>();
            triggerLocked = true;
            startAnimator.setEnding(true);
            endAnimator.setEnding(true);
            MyGameManager.Instance.setWinning();
            isEnd = true;
        }
    }

    public void resetPosOfPlayer()
    {       
        transform.position = new Vector3(MapReader.Instance.levelData.start[0], 0, -MapReader.Instance.levelData.start[1]);
    }

    public void deleteWallInGrid(Vector3 wallPos)
    {
        GridManager.Instance.GetNode((int)wallPos.x, -(int)wallPos.z).setWalkable(true);
        //move.ResetTempVecToCheck();
    }

    public void takeDamaged()
    {
        StartCoroutine(takeDamageCorutine());
        move.ResetTempVecToCheck();
    }

    private IEnumerator takeDamageCorutine()
    {
        move.StopMoving();
        AudioManager.instance.PlaySFX(AudioManager.instance.Collide);
        startAnimator.setDamaging(true, PlayerHealth);
        yield return new WaitForSeconds(1f);
        if (enemyAnimator != null) 
        {
            enemyAnimator.setAttacking(false);
        }
        triggerLocked = false;
        startAnimator.setDamaging(false, PlayerHealth);
        PlayerHealth--;
        OnHealthChanged?.Invoke(this, new OnHealthChangedEventHandler { health =  PlayerHealth });
        if (PlayerHealth > 0)
        {
            resetPosOfPlayer();
        }
    }

    public bool getIsEnd()
    {
        return isEnd;
    }

    public int getPlayerHealth()
    {
        return PlayerHealth;
    }
}
