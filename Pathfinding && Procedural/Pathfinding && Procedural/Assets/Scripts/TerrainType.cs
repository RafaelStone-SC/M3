using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TerrainType", menuName = "TBS/TerrainType")]
public class TerrainType : ScriptableObject
{
    public int ID;
    public string DisplayName;
    [TextArea] public string Description;
    public Color DebugColor = Color.white;

  
    public GameObject BasePrefab; 
   
    public List<GameObject> DecorationPrefabs = new List<GameObject>();
    [Range(0f, 1f)] public float DecorationChance = 0.2f;
}
