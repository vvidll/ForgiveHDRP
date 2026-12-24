using UnityEngine;
using System;

public class TerrainTreeToggle : MonoBehaviour
{
    [Obsolete]
    private void OnEnable()
    {
        var terrains = FindObjectsByType<Terrain>(FindObjectsSortMode.None);
        foreach (Terrain terrain in terrains)
        {
            terrain.drawTreesAndFoliage = false;
        }
    }

    [Obsolete]
    private void OnDisable()
    {
        var terrains = FindObjectsByType<Terrain>(FindObjectsSortMode.None);
        foreach (Terrain terrain in terrains)
        {
            terrain.drawTreesAndFoliage = true;
        }
    }
}
