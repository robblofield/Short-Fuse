using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    [SerializeField] private PlayerController player;
    [SerializeField] public bool playerGrounded;
    [SerializeField] private ScreenManager screenManager;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private Checkpoint lastCheckpoint;
    [SerializeField] private Checkpoint pendingCheckpoint;

    private ScreenBounds respawnScreen;

    [Header("Enemy Buses")]
    [SerializeField] private List<GameObject> activeEnemies = new List<GameObject>();
    [SerializeField] private List<GameObject> pendingEnemies = new List<GameObject>();
    [SerializeField] private List<GameObject> confirmedEnemies = new List<GameObject>();

    public void RegisterEnemy(GameObject enemy)
    {
        activeEnemies.Add(enemy);
    }

    public void EnemyDefeated(GameObject enemy)
    {
        if (activeEnemies.Remove(enemy))
        {
            pendingEnemies.Add(enemy);
            enemy.SetActive(false);
        }
    }
    private void RestoreEnemies()
    {
        foreach (GameObject enemy in pendingEnemies)
        {
            enemy.SetActive(true);
        }

        // Move pending to active and clear
        activeEnemies.AddRange(pendingEnemies);
        pendingEnemies.Clear();
    }

    public void ReachCheckpoint(Checkpoint checkpoint)
    {
        if (respawning || checkpoint == lastCheckpoint)
        {
            return;
        }

        pendingCheckpoint = checkpoint;

        Debug.Log("Checkpoint reached, awaiting landing.");
    }

    private void ConfirmCheckpoint()
    {
        lastCheckpoint = pendingCheckpoint;

        respawnPoint = lastCheckpoint.transform;
        respawnScreen = screenManager.CurrentScreen;

        // Move pending to confirmed and clear.
        confirmedEnemies.AddRange(pendingEnemies);
        pendingEnemies.Clear();

        pendingCheckpoint = null;

        Debug.Log("Checkpoint confirmed: " + lastCheckpoint.name);
    }

    private void Update()
    {
        if (pendingCheckpoint != null & playerGrounded && !respawning && !screenManager.IsTransitioning)
        {
            ConfirmCheckpoint();
        }
    }




    private bool respawning;

    private void Awake()
    {
        Instance = this;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        respawnScreen = screenManager.CurrentScreen;
    }

    public void PlayerDied()
    {
        if (respawning || screenManager.IsTransitioning)
        {
            return;
        }

        respawning = true;

        //discard any unconfirmed checkpoints
        pendingCheckpoint = null;

        StartCoroutine(RespawnRoutine());

    }

    private IEnumerator RespawnRoutine()
    {
        yield return null;

        RestoreEnemies();

        Vector2 position = respawnPoint.position;

        player.Respawn(position);

        screenManager.ResetScreen(respawnScreen, position);

        Debug.Log("Player respawn!");

        respawning = false;

    }

}
