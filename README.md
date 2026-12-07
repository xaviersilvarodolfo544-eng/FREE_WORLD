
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
# FREE_WORLD - Assets

Arquivos e recursos do jogo.

## Pastas
- Characters: personagens
- Weapons: armas
- Maps: mapas
- Enemies: inimigos
- UI: interface do jogo
- Audio: sons e músicas
# FREE_WORLD
FREE_WORLD — jogo criado com IA
