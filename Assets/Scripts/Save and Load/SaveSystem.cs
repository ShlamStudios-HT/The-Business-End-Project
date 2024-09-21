using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class SaveSystem
{
    public static void SaveGame(GameManager gameManager)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/game_save.dat";
        FileStream stream = new FileStream(path, FileMode.Create);

        SaveData data = new SaveData(gameManager.player.position);

        formatter.Serialize(stream, data);
        stream.Close();
    }

    public static SaveData LoadGame()
    {
        string path = Application.persistentDataPath + "/game_save.dat";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            SaveData data = formatter.Deserialize(stream) as SaveData;
            stream.Close();
            return data;
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
            return null;
        }
    }

    // Add this method to check if save data exists
    public static bool HasSaveData()
    {
        string path = Application.persistentDataPath + "/game_save.dat";
        return File.Exists(path);
    }

    internal static bool HasSaveData(int currentSaveSlot)
    {
        throw new NotImplementedException();
    }
}

[System.Serializable]
public class SaveData
{
    public float[] checkpointPosition;

    public SaveData(Vector3 position)
    {
        checkpointPosition = new float[3];
        checkpointPosition[0] = position.x;
        checkpointPosition[1] = position.y;
        checkpointPosition[2] = position.z;
    }

    public Vector3 GetCheckpointPosition()
    {
        return new Vector3(checkpointPosition[0], checkpointPosition[1], checkpointPosition[2]);
    }
}