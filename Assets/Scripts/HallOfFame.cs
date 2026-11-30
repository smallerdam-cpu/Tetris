using System.Collections.Generic;
using UnityEngine;

// v5.0.4 - Salón de la Fama (local, top 3)
// Guarda los 3 mejores puntajes en PlayerPrefs, por PC.
// Empieza vacío: se llena solo cuando alguien termina una partida.
// Ordena por puntaje, no por nivel.
public static class HallOfFame
{
    public const int MaxEntries = 3;

    // Un lugar del top 3: nombre, puntaje y nivel de esa partida.
    [System.Serializable]
    public struct Entry
    {
        public string playerName;
        public int score;
        public int level;
    }

    private const string CountKey = "HallOfFame_Count";

    private static string NameKey(int index)
    {
        return "HallOfFame_" + index + "_Name";
    }

    private static string ScoreKey(int index)
    {
        return "HallOfFame_" + index + "_Score";
    }

    private static string LevelKey(int index)
    {
        return "HallOfFame_" + index + "_Level";
    }

    // Lee el top 3 guardado. Si no hay nada, devuelve lista vacía.
    public static List<Entry> GetTop()
    {
        List<Entry> top = new List<Entry>();
        int count = PlayerPrefs.GetInt(CountKey, 0);

        for (int i = 0; i < count && i < MaxEntries; i++)
        {
            Entry entry = new Entry();
            entry.playerName = PlayerPrefs.GetString(NameKey(i), "Sin jugador");
            entry.score = PlayerPrefs.GetInt(ScoreKey(i), 0);
            entry.level = PlayerPrefs.GetInt(LevelKey(i), 1);
            top.Add(entry);
        }

        return top;
    }

    // Devuelve el primer lugar, o null si todavía no hay nadie.
    public static Entry? GetFirst()
    {
        List<Entry> top = GetTop();
        if (top.Count == 0) return null;
        return top[0];
    }

    // Guarda un puntaje final. Devuelve el puesto (0, 1 o 2) si entró
    // al top 3, o -1 si no alcanzó. No guarda puntajes de 0.
    public static int AddScore(string playerName, int score, int level)
    {
        if (score <= 0) return -1;
        if (string.IsNullOrEmpty(playerName)) playerName = "Sin nombre";

        List<Entry> top = GetTop();

        Entry entry = new Entry();
        entry.playerName = playerName;
        entry.score = score;
        entry.level = level;
        top.Add(entry);

        // Ordenar de mayor a menor puntaje.
        top.Sort((a, b) => b.score.CompareTo(a.score));

        // Quedarse solo con los 3 primeros.
        if (top.Count > MaxEntries)
            top.RemoveRange(MaxEntries, top.Count - MaxEntries);

        SaveTop(top);

        // Buscar en qué puesto quedó la partida que acabamos de guardar.
        for (int i = 0; i < top.Count; i++)
        {
            if (top[i].playerName == playerName && top[i].score == score && top[i].level == level)
                return i;
        }

        return -1;
    }

    private static void SaveTop(List<Entry> top)
    {
        PlayerPrefs.SetInt(CountKey, top.Count);

        for (int i = 0; i < top.Count; i++)
        {
            PlayerPrefs.SetString(NameKey(i), top[i].playerName);
            PlayerPrefs.SetInt(ScoreKey(i), top[i].score);
            PlayerPrefs.SetInt(LevelKey(i), top[i].level);
        }

        PlayerPrefs.Save();
    }
}