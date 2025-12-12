using UnityEngine;
[System.Serializable]
public class HexCellData
{
    public int q;
    public int r;
    public int terrainIndex;
    public TerrainType terrainType;
    public Vector3 worldPosition;

    public TileBehaviour tileBehaviour;
}
