using UnityEngine;
using System.IO;
using System;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystemGame
{
    static string savepath = Path.Combine(Application.persistentDataPath);
    #region new Data
    public static void SaveData(DataPlayer data)
    {
        if (!System.IO.Directory.Exists(savepath))
        {
            System.IO.Directory.CreateDirectory(savepath);
        }
        if (data == null)
            data = new DataPlayer();
        
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Path.Combine(savepath, "dataplayer.fun");
        
        FileStream stream = new FileStream(path, FileMode.Create);
        formatter.Serialize(stream, data);
        stream.Close();
        Debug.Log("file in" + path);
    }

    public static DataPlayer LoadDataPlayer()
    {
        string path = Path.Combine(savepath, "dataplayer.fun");
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            DataPlayer dataPlayer = formatter.Deserialize(stream) as DataPlayer;
            stream.Close();
            return dataPlayer;
        }
        else
        {
            Debug.Log("save file not found in" + path);
            return null;
        }
    }
    #endregion
}
