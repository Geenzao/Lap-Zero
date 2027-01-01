using System.IO;
using UnityEngine;

// Sauvegarde le record et le fantôme dans un fichier JSON.
public static class SaveSystem
{
    static string GetPath()
    {
        // Dossier prévu par Unity pour les sauvegardes du joueur
        return Path.Combine(Application.persistentDataPath, "record.json");
    }

    public static void Save(GhostData data)
    {
        File.WriteAllText(GetPath(), JsonUtility.ToJson(data));
        Debug.Log("Record sauvegardé : " + GetPath());
    }

    // Renvoie null s'il n'y a pas encore de record
    public static GhostData Load()
    {
        if (!File.Exists(GetPath())) return null;

        return JsonUtility.FromJson<GhostData>(File.ReadAllText(GetPath()));
    }

    public static void Delete()
    {
        File.Delete(GetPath());
    }
}
