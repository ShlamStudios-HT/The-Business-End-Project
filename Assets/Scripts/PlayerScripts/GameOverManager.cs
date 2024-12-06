using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint; // Assign in the inspector
    [SerializeField] private GameObject gameOverUI; // Game Over GUI

    private bool isGameOver = false;

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        // Show Game Over UI
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
            // Unlock cursor for mouse interaction
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void Retry()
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

        // Lock cursor back if needed
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isGameOver = false;
    }

    public void Quit()
    {
        Application.Quit();
    }
}
