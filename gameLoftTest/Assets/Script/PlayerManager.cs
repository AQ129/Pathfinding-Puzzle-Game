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
    //public event EventHandler OnTrigger;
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
            takeDamaged();
            deleteWallInGrid(other.gameObject.transform.position);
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
            EndAnimator endAnimator = other.gameObject.GetComponent<EndAnimator>();
            triggerLocked = true;
            startAnimator.setEnding(true);
            endAnimator.setEnding(true);
        }
    }

    public void resetPosOfPlayer()
    {       
        transform.position = new Vector3(MapReader.Instance.levelData.start[0], 0, -MapReader.Instance.levelData.start[1]);
    }

    public void deleteWallInGrid(Vector3 wallPos)
    {
        GridManager.Instance.GetNode((int)wallPos.x, -(int)wallPos.z).setWalkable(true);
    }

    public void takeDamaged()
    {
        StartCoroutine(takeDamageCorutine());
    }

    private IEnumerator takeDamageCorutine()
    {
        move.StopMoving();
        startAnimator.setDamaging(true, PlayerHealth);
        yield return new WaitForSeconds(1.1f);
        if (enemyAnimator != null) 
        {
            enemyAnimator.setAttacking(false);
        }
        triggerLocked = false;
        startAnimator.setDamaging(false, PlayerHealth);
        PlayerHealth--;
        if (PlayerHealth > 0)
        {
            resetPosOfPlayer();
        }
    }
}
