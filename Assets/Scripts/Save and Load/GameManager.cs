using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Transform player;  // Reference to the player
    private Vector3 checkpointPosition;
    private int currentSaveSlot = 1;  // Default to save slot 1

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);  // Persist GameManager between scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Load the saved data from the selected slot at the start
        if (SaveSystem.HasSaveData(currentSaveSlot))
        {
            LoadGame();
        }
        else
        {
            // Set a default checkpoint position, e.g., the start of the level
            checkpointPosition = player.position;
        }
    }

    // Method to select a save slot
    public void SelectSaveSlot(int slot)
    {
        currentSaveSlot = slot;
        Debug.Log("Selected Save Slot: " + slot);
    }

    public void SetCheckpoint(Vector3 newCheckpointPosition)
    {
        checkpointPosition = newCheckpointPosition;
        SaveGame();
    }

    public void RespawnPlayer()
    {
        player.position = checkpointPosition;
    }

    public void SaveGame()
    {
        SaveSystem.SaveGame(this);
        Debug.Log("Game saved.");
    }

    public void LoadGame()
{
    // No arguments passed to HasSaveData()
    if (SaveSystem.HasSaveData())
    {
        SaveData data = SaveSystem.LoadGame();
        if (data != null)
        {
            checkpointPosition = data.GetCheckpointPosition();
            player.position = checkpointPosition;
            Debug.Log("Game loaded.");
        }
    }
    else
    {
        Debug.LogError("No save data found.");
    }
}
}