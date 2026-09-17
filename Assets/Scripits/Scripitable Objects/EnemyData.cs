using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Game Data/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Base Settings")]
    public string enemyName = "Enemy";
    public int maxHealth = 100;
    public float moveSpeed = 3f;

    [Header("Combat Settings")]
    public float attackRange = 2f;
    public float detectionRange = 10f;
    public int damage = 10;

    [Header("Visuals & Sound")]
    public GameObject modelPrefab;
    public AudioClip attackSound;
}
