using UnityEngine;

public static class SaveSystem
{
    public static void SaveProgress(int level, int coins)
    {
        PlayerPrefs.SetInt("PlayerLevel", level);
        PlayerPrefs.SetInt("PlayerCoins", coins);
        PlayerPrefs.Save();

        Debug.Log("Progresso salvo!");
    }

    public static int LoadLevel()
    {
        return PlayerPrefs.GetInt("PlayerLevel", 1);
    }

    public static int LoadCoins()
    {
        return PlayerPrefs.GetInt("PlayerCoins", 0);
    }

    public static void DeleteProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}