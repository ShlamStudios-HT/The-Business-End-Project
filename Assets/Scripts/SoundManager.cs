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
            DontDestroyOnLoad(this.gameObject);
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

    // Emit a sound at a specific location with a given sound level
    public void MakeSound(Vector3 position, int soundLevel)
    {
        Debug.Log("Sound emitted at: " + position + " with sound level: " + soundLevel);

        // Notify all enemies in the scene
        EnemyAI[] enemies = FindObjectsOfType<EnemyAI>();
        foreach (EnemyAI enemy in enemies)
        {
            enemy.HearSound(position, soundLevel);
        }
    }
}
