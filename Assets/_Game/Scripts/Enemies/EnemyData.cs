using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    public String enemyName;
    public GameObject enemyPrefab;

    [Header("Stats")]
    public int health;
    public int damage;
}
