using System;
using Unity.VisualScripting;
using UnityEngine;


// Keeps track of the player's score.
// It's a singleton: there is only ever one, reachable from any script
// through ScoreManager.Instance.
public class ScoreManager : MonoBehaviour
{
    // The single shared instance that any script can reach.
    // "static" means it belongs to the class, not to one object.
    public static ScoreManager Instance { get; private set; }


    // Anyone can read the score, only ScoreManager can change it
    public int Score { get; private set; }

    // "static" means this value belongs to the ScoreManager CLASS,
    // not to one ScoreManager object. Objects are destroyed when a
    // new scene loads, but static values stay in memory.
    public static int FinalScore { get; private set; }

    // Anyone can read the score, only ScoreManager can change it
    public int enemyCount;

    [SerializeField]
    public GameObject finalDoor;

    private bool trackingStarted = false;
    private bool doorUnlocked = false;


    // Awake runs before any Start(), so Instance is ready before coins need it
    private void Awake()
    {
        // If a ScoreManager already exists, remove this extra component
        // (only the script, not the whole Player)
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }


        // Otherwise, this is the one and only ScoreManager
        Instance = this;
    }

    void Update()
    {
        if (trackingStarted && enemyCount <= 0 && !doorUnlocked)
        {
            doorUnlocked = true;

            Debug.Log("All enemies dead. Door open.");

            Destroy(finalDoor);
        }
    }

    public void AddEnemy()
    {
        enemyCount++;

        Debug.Log("Enemies added to the count: " + enemyCount);
    }

    public void LoseEnemy()
    {
        if (enemyCount <= 0)
        {
            return;
        }

        enemyCount--;

        Debug.Log("Enemies left: " + enemyCount);
    }

    public void TrackEnemies()
    {
        trackingStarted = true;

        Debug.Log("Enemies Alive: " + enemyCount);
    }

    public int TotalEnemies()
    {
        return enemyCount;
    }
}