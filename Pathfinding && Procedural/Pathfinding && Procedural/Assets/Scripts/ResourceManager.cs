using UnityEngine;
using System.Collections.Generic;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    
    public List<TerrainType> TerrainTypes = new List<TerrainType>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int TerrainCount => TerrainTypes != null ? TerrainTypes.Count : 0;
    public TerrainType GetTerrainByIndex(int idx)
    {
        if (TerrainTypes == null || TerrainTypes.Count == 0) return null;
        if (idx < 0) idx = 0;
        if (idx >= TerrainTypes.Count) idx = TerrainTypes.Count - 1;
        return TerrainTypes[idx];
    }
}
