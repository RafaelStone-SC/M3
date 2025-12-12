using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


public class HexGridGenerator : MonoBehaviour
{
    public int Radius = 10;
    public float HexSize = 1f;
    public bool PointyTop = true;

   
    public List<HexCellData> Cells { get; private set; } = new List<HexCellData>();

    private Task<List<HexCellData>> generationTask;
    private Vector3 gridOrigin;

    private void Start()
    {
        gridOrigin = transform.position;
       
        generationTask = Task.Run(() => GenerateDataThreadSafe(Radius));
    }

    private void Update()
    {
        if (generationTask != null && generationTask.IsCompleted)
        {
            if (generationTask.IsFaulted)
            {
                
                generationTask = null;
                return;
            }

            Cells = generationTask.Result;
            
            for (int i = 0; i < Cells.Count; i++)
            {
                var c = Cells[i];
                c.terrainType = ResourceManager.Instance != null ? ResourceManager.Instance.GetTerrainByIndex(c.terrainIndex) : null;
                c.worldPosition = HexMetrics.Center(HexSize, c.q, c.r, PointyTop) + gridOrigin;
            }

            Debug.Log($"HexGridGenerator: generated {Cells.Count} cells.");
            generationTask = null;

            
        }
    }

   
    private List<HexCellData> GenerateDataThreadSafe(int radius)
    {
        var list = new List<HexCellData>();
        var rng = new System.Random();

        

        for (int r = -radius; r <= radius; r++)
        {
            int q1 = Mathf.Max(-radius, -r - radius);
            int q2 = Mathf.Min(radius, -r + radius);

            for (int q = q1; q <= q2; q++)
            {
                var cell = new HexCellData();
                cell.q = q;
                cell.r = r;

               
                float nx = q * 0.5f;
                float nz = r * 0.5f;
                float n = Mathf.PerlinNoise(nx * 0.1f + 0.5f, nz * 0.1f + 0.5f); 
               
                int terrainCount = (ResourceManager.Instance != null) ? ResourceManager.Instance.TerrainCount : 1;
                if (terrainCount <= 0) terrainCount = 1;
                cell.terrainIndex = rng.Next(0, terrainCount);

                list.Add(cell);
            }
        }

        return list;
    }
}
