using UnityEngine;
using UnityEngine.SceneManagement;
public class GameOverManager : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint; // Assign in the inspector
    [SerializeField] public GameObject gameOverUI; // Game Over GUI

    private bool isGameOver = false;

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("Game Over triggered!");

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true); // Enable Game Over UI
            Debug.Log("Game Over UI shown.");
            Cursor.lockState = CursorLockMode.None; // Unlock the cursor
            Cursor.visible = true;
        }
        else
        {
            Debug.LogError("Game Over UI not assigned! Please assign it in the inspector.");
        }
    }

    public void Retry()
    {
        Debug.Log("Retrying game...");

        if (Player.mainPlayer != null)
        {
            Player.mainPlayer.EnableControls();  // Re-enable controls
            Debug.Log("Player controls enabled.");
        }
        else
        {
            Debug.LogError("Player.mainPlayer is null!");
        }

        // Get the updated respawn point
        Transform respawn = FindObjectOfType<RespawnManager>().GetRespawnPoint();
        if (respawn != null)
        {
            Player.mainPlayer.transform.position = respawn.position;
            Debug.Log("Player position reset to new respawn point.");
        }

        // Hide Game Over UI
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
            Debug.Log("Game Over UI hidden.");
        }
        else
        {
            Debug.LogError("Game Over UI not assigned!");
        }

        // Reset player position to respawn point
        if (Player.mainPlayer != null && respawnPoint != null)
        {
            Player.mainPlayer.transform.position = respawnPoint.position;
            Debug.Log("Player position reset to respawn point.");
        }
        else
        {
            Debug.LogError("Respawn point or player is null!");
        }

        // Lock the cursor back to the default state (after retrying)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isGameOver = false;
    }

    public void Quit()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}
