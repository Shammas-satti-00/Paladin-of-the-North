//using UnityEngine;
//using System.Collections.Generic;

//public class EnemySpawner : MonoBehaviour
//{
//    [Header("Spawn Settings")]
//    public GameObject enemyPrefab;
//    public Transform[] spawnPoints;
//    public float spawnInterval = 5f;
//    public int maxEnemies = 10;
//    public bool usePooling = true;

//    [Header("Debug")]
//    public bool enableDebug = true;

//    private List<GameObject> activeEnemies = new List<GameObject>();
//    private float timer;

//    void Start()
//    {
        
//            this.enabled = false; // disables the spawner script for now
        

      
//    }

//    void Update()
//    {
//        timer += Time.deltaTime;

//        if (timer >= spawnInterval)
//        { timer = 0f;
//            SpawnEnemy();
//        }

//        CleanupDestroyedEnemies();
//    }

//    void SpawnEnemy()
//    {
//        if (enemyPrefab == null)
//        {
//            Debug.LogError("❌ Enemy prefab not assigned!");
//            return;
//        }

//        if (spawnPoints == null || spawnPoints.Length == 0)
//        {
//            Debug.LogError("❌ No spawn points assigned!");
//            return;
//        }

//        if (activeEnemies.Count >= maxEnemies)
//        {
//            if (enableDebug)
//                Debug.Log("⚠️ Max enemy limit reached, skipping spawn.");
//            return;
//        }

//        int randomIndex = Random.Range(0, spawnPoints.Length);
//        Transform spawnPoint = spawnPoints[randomIndex];

//        if (spawnPoint == null)
//        {
//            Debug.LogWarning("⚠️ Spawn point is null — skipping.");
//            return;
//        }

//        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
//        if (enemy != null)
//        {
//            activeEnemies.Add(enemy);
//            if (enableDebug)
//                Debug.Log($"🧟 Spawned enemy at {spawnPoint.name}");
//        }
//    }

//    void CleanupDestroyedEnemies()
//    {
//        // Remove null/destroyed entries safely
//        for (int i = activeEnemies.Count - 1; i >= 0; i--)
//        {
//            if (activeEnemies[i] == null)
//            {
//                activeEnemies.RemoveAt(i);
//                if (enableDebug)
//                    Debug.Log("🧹 Cleaned up destroyed enemy reference.");
//            }
//        }
//    }
//}
