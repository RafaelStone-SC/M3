using UnityEngine;

[CreateAssetMenu(fileName = "BuildingType", menuName = "TBS/Building Type")]
public class BuildingType : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;

    
    public GameObject prefabReal;          
    public GameObject ghostValidPrefab;    
    public GameObject ghostInvalidPrefab;

   
    public bool requiresClearTile = true;

    
    public ResourceBundle cost;
}

