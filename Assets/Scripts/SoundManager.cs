using UnityEngine;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    // Singleton pattern for easy access
    public static SoundManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // List to keep track of active enemies
    private List<EnemyAI> enemies = new List<EnemyAI>();

    // Register enemies so they can listen for sounds
    public void RegisterEnemy(EnemyAI enemy)
    {
        enemies.Add(enemy);
    }

    // Method to create a sound
    public void MakeSound(Vector3 position, int level)
    {
        foreach (EnemyAI enemy in enemies)
        {
            enemy.OnSoundHeard(position, level);
        }
    }
}
