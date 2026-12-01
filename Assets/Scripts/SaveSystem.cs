using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int seedMapa;
    public float posX;
    public float posY;
    public float posZ;
    public float vidaActual;
    public float manaActual;
    public int pocionesVida;
    public int pocionesMana;
}

public static class SaveSystem
{
    public static bool CargarAlIniciar = false;

    private static string RutaArchivo => Application.persistentDataPath + "/savegame.json";

    public static void Guardar(SaveData data)
    {
        if (data == null) return;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(RutaArchivo, json);
    }

    public static SaveData Cargar()
    {
        if (!ExisteGuardado()) return null;

        string json = File.ReadAllText(RutaArchivo);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static bool ExisteGuardado()
    {
        return File.Exists(RutaArchivo);
    }
}
