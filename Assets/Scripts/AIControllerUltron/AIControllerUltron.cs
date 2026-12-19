using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class AIControllerUltron : MonoBehaviour
{
    public NavMeshAgent Agent { get; private set; }
    public StateMachine StateMachine { get; private set; }
    public AIAnimationControllerUltron aiAnimationController { get; private set; }

    private int beatCount = 4;
    // public Animator Animator { get; private set; } // Not needed since we're not using animations
    public Transform Player;

    public float AttackRange = 2f; // New attack range variable
    public LayerMask PlayerLayer;
    public StateType currentState;

    [Header("Attack Settings")]
    public GameObject cannonPrefab;
    public Collider closeRangeAttackCollider; 
    public Collider longRangeAttackCollider; 
    public Collider summonRangeAttackCollider; 
    public float attackCooldown = 6.5f; 
    public float lastAttackTime = -999f; 
    public bool canSummon = false;
    public GameObject[] minions;

    [Header("Vision Settings")]
    public float viewDistance = 10f;
    public float viewAngle = 90f;
    public float eyeHeight = 1.6f; // where the AI "looks" from
    public LayerMask obstacleMask;
    public LayerMask playerMask;

    [Header("Vision Stability")]
    public float visionPersistence = 0.5f; // seconds to keep seeing after losing sight
    private float lastSeenTime = -999f;

    [Header("Enemy Stats")]
    public int maxHealth = 1750;
    public int health = 250;
    public bool isDead = false;
    public bool extraLife = true;
    public bool canDie = false;
    public int damage = 20;

    [Header("Voicelines")]
    public bool introVoiceLinePlayed = false;
    public bool halfDeathVoiceLinePlayed = false;

    // Add State Machine code Here
    void Start()
    {

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            Player = playerObject.transform;
        }

        Agent = GetComponent<NavMeshAgent>();
        aiAnimationController = GetComponent<AIAnimationControllerUltron>();

        // Animator = GetComponent<Animator>(); // Commented out since we're not using animations

        StateMachine = new StateMachine();
        StateMachine.AddState(new IdleStateUltron(this));
        StateMachine.AddState(new RoamingstateUltron(this));
        StateMachine.AddState(new ChaseStateUltron(this));
        StateMachine.AddState(new AttackStateUltron(this)); // Add the new AttackState

        StateMachine.TransitionToState(StateType.Idle);
    }

    void Update()
    {
        if (!isDead)
        {
            StateMachine.Update();
            currentState = StateMachine.GetCurrentStateType();
        }

        if (health == maxHealth && introVoiceLinePlayed == false)
        { 
            introVoiceLinePlayed = true;
            SoundManager.PlaySound(SoundType.Ultron, 0.2f, 1);
        }

        if (health <= (maxHealth / 2) && halfDeathVoiceLinePlayed == false)
        { 
            halfDeathVoiceLinePlayed = true;
            SoundManager.PlaySound(SoundType.Ultron, 0.2f, 2);
        }
    }


    // 
    public bool CanSeePlayer()
    {
        if (Player == null)
        {
            return false;
        }

        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPosition = Player.position + Vector3.up * 0.5f;
        Vector3 directionToPlayer = (targetPosition - eyePosition).normalized;
        float distanceToPlayer = Vector3.Distance(eyePosition, targetPosition);
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

        // Check field of view
        if (angleToPlayer > viewAngle / 2f)
        {
            return Time.time - lastSeenTime < visionPersistence;
        }

        // Check distance
        if (distanceToPlayer > viewDistance)
        {
            return Time.time - lastSeenTime < visionPersistence;
        }

        // Perform raycast
        if (Physics.Raycast(eyePosition, directionToPlayer, out RaycastHit hit, viewDistance))
        {
            // If hit the player
            if (hit.transform == Player)
            {
                lastSeenTime = Time.time;
                return true;
            }
        }
    

        // If recently seen, still count as visible
        bool recentlySeen = Time.time - lastSeenTime < visionPersistence;

        return recentlySeen;
    }

    public bool AbilityCooldownElapsed() => Time.time - lastAttackTime >= attackCooldown;
    

    public bool PlayerInAttackRange()
    {
        return closeRangeAttackCollider.bounds.Contains(Player.position) ||
               longRangeAttackCollider.bounds.Contains(Player.position) ||
               summonRangeAttackCollider.bounds.Contains(Player.position);
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        health -= damage;

        Debug.Log("Enemy Health: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * viewDistance);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * viewDistance);
    }

    public void Die()
    {
        if (isDead) {return;}

        if (extraLife)
        {
            isDead = true;
            Agent.isStopped = true;
            Agent.ResetPath();
            Agent.enabled = false;

            aiAnimationController.animator.SetFloat("CharacterSpeed", 0f);
            aiAnimationController.animator.SetTrigger("doDeath");

            
            if (beatCount > 0)
            {
                InvokeRepeating("PlayDeathSound", 5f, 3f);
            }
            return;       
        }

        if (!extraLife && !aiAnimationController.isAttacking && !canDie)
        {
            health = maxHealth - 500;
            canDie = true;
            aiAnimationController.animator.SetTrigger("BackToFighting");
            Debug.Log("activated fighting mode yeahhhhh!!!");
            StateMachine.TransitionToState(StateType.Chase);
            return;
        }
        
        if (canDie)
        {
            isDead = true;
            Agent.isStopped = true;
            Agent.ResetPath();
            Agent.enabled = false;

            aiAnimationController.animator.SetFloat("CharacterSpeed", 0f);
            aiAnimationController.animator.SetTrigger("doDeath");
            SoundManager.PlaySound(SoundType.Ultron, 0.2f, 3);

            
            Destroy(gameObject, 15f);
        }     
    }

    private void PlayDeathSound()
    {
        SoundManager.PlaySound(SoundType.Ultron, 0.2f, 0);
        beatCount--;
        Debug.Log("We are herrrreeee in beat count = " + beatCount);

        if (beatCount <= 0)
        {
            CancelInvoke("PlayDeathSound");
            SoundManager.PlaySound(SoundType.Ultron, 0.2f, 4);
            aiAnimationController.animator.SetTrigger("doRevive");
        }
    }

    public void Revive()
    {
        isDead = false;
        Agent.enabled = true;
        Agent.isStopped = false;
        canSummon = true;
        extraLife = false;
    }

    public void SummonMinion()
    {
        GameObject mob = minions[Random.Range(0,5)];

        Vector3 spawnPosition = new Vector3(Random.Range(this.transform.position.x - 10, this.transform.position.x + 10), 0, Random.Range(this.transform.position.z - 10, this.transform.position.z + 10));

        Instantiate(mob, spawnPosition, Quaternion.identity);

        int summonChoice = Random.Range(0,2);
        SoundManager.PlaySound(SoundType.Ultron, 0.2f , Random.Range(0, 2) == 0 ? 5 : 6);
        
    }
}
