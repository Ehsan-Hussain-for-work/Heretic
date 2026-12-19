using System;
using UnityEngine; 
using UnityEngine.AI; 
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Animator))]
public class AIAnimationControllerUltron : MonoBehaviour
{
    public Animator animator { get; private set; }
    public bool isAttacking { get; private set; } = false;
    private AIControllerUltron aiController;
    private NavMeshAgent agent;


    void Awake()
    {
        animator = GetComponent<Animator>();
        aiController = GetComponent<AIControllerUltron>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Update animation parameters 
        UpdateAnimations();
    }

    void UpdateAnimations()
    {
        float speed = agent != null ? agent.velocity.magnitude : 0f;
        animator.SetFloat("CharacterSpeed", speed);
    }

    void AttackStarted() // Attack Animation Event to stop the AI from moving during the attack 
    {
        isAttacking = true;
        aiController.Agent.isStopped = true;
    }
    void AttackEnded() // Attack Animation Event to start the AI after the attack
    {
        isAttacking = false;
        aiController.Agent.isStopped = false;
    }

    void LaserSpawn() // Attack Animation Event to spawn the laser 
    {
        if (aiController.Player != null)
        {
            Transform cannon = aiController.cannonPrefab.transform; // Adjust the spawn position to be in front of the cannon
            Vector3 spawnPosition = cannon.position + cannon.forward + Vector3.up * 0.8f + Vector3.left * 0.55f; // Adjust the spawn position to be in front of the cannon and slightly above the ground
            GameObject laserPrefab = Resources.Load<GameObject>("UltronLaser");

            if (laserPrefab == null) {return;}

            Vector3 target = aiController.Player.position + Vector3.up * 1.5f;
            Vector3 direction = (target - spawnPosition).normalized;
            
            Quaternion rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);
            GameObject laser = Instantiate(laserPrefab, spawnPosition, rotation);

            Rigidbody rb = laser.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = direction * 10f;
            }
            Destroy(laser, 4f);
            
        }
    }
}
