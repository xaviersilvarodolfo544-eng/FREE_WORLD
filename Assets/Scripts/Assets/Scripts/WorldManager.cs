
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    public string worldName = "FREE_WORLD";

    public int totalAreas = 5;

    public int currentArea = 1;

    public bool worldLoaded = false;

    void Start()
    {
        LoadWorld();
    }

    public void LoadWorld()
    {
        worldLoaded = true;

        Debug.Log("Bem-vindo ao " + worldName);
        Debug.Log("Mundo carregado!");
    }

    public void ChangeArea(int area)
    {
        if (area < 1 || area > totalAreas)
            return;

        currentArea = area;

        Debug.Log("Área atual: " + currentArea);
    }
}
