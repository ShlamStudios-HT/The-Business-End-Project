using UnityEngine;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint; // Assign in the inspector
    [SerializeField] private GameObject gameOverUI; // Game Over GUI
    [SerializeField] private float respawnDelay = 5f; // Time before respawn

    private bool isGameOver = false;

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        // Show Game Over UI
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        // Delay respawn
        Invoke(nameof(RespawnPlayer), respawnDelay);
    }

    private void RespawnPlayer()
    {
        // Hide Game Over UI
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }

        // Reset player position to respawn point
        if (Player.mainPlayer != null && respawnPoint != null)
        {
            Player.mainPlayer.transform.position = respawnPoint.position;
        }

        isGameOver = false;
    }
}
