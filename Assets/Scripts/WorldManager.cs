using UnityEngine;

public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance;

    public int enemiesDefeated = 0;
    public int totalMissions = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void EnemyDefeated()
    {
        enemiesDefeated++;
        Debug.Log("Inimigos derrotados: " + enemiesDefeated);
    }

    public void CompleteMission()
    {
        totalMissions++;
        Debug.Log("Missões concluídas: " + totalMissions);
    }
}