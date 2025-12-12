using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HexPathfinding : MonoBehaviour
{
    public static HexPathfinding Instance { get; private set; }

   
    public HexGridGenerator gridGenerator;

    public HexGridGenerator GridGenerator => gridGenerator;

    private Dictionary<(int q, int r), HexCellData> cellsByCoord =
        new Dictionary<(int q, int r), HexCellData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(InitWhenGridReady());
    }

    private IEnumerator InitWhenGridReady()
    {
        if (gridGenerator == null)
            gridGenerator = FindObjectOfType<HexGridGenerator>();

        while (gridGenerator == null || gridGenerator.Cells == null || gridGenerator.Cells.Count == 0)
            yield return null;

        BuildLookup();
    }

    private void BuildLookup()
    {
        cellsByCoord.Clear();
        foreach (var c in gridGenerator.Cells)
        {
            cellsByCoord[(c.q, c.r)] = c;
        }
       
    }

   

    public HexCellData GetClosestCell(Vector3 worldPos)
    {
        if (gridGenerator == null || gridGenerator.Cells == null || gridGenerator.Cells.Count == 0)
            return null;

        HexCellData best = null;
        float bestDist = float.MaxValue;

        foreach (var c in gridGenerator.Cells)
        {
            float d = (c.worldPosition - worldPos).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = c;
            }
        }
        return best;
    }

    private IEnumerable<HexCellData> GetNeighbors(HexCellData cell)
    {
        if (cell == null) yield break;

        int q = cell.q;
        int r = cell.r;

        (int dq, int dr)[] dirs = new (int, int)[]
        {
            ( 1, 0),
            (-1, 0),
            ( 0, 1),
            ( 0,-1),
            ( 1,-1),
            (-1, 1)
        };

        foreach (var (dq, dr) in dirs)
        {
            var key = (q + dq, r + dr);
            if (cellsByCoord.TryGetValue(key, out var neighbor))
                yield return neighbor;
        }
    }

    private int HexDistance(HexCellData a, HexCellData b)
    {
        int dx = a.q - b.q;
        int dz = a.r - b.r;
        int dy = (-a.q - a.r) - (-b.q - b.r);
        dx = Mathf.Abs(dx);
        dy = Mathf.Abs(dy);
        dz = Mathf.Abs(dz);
        return (dx + dy + dz) / 2;
    }

    private bool IsWalkable(HexCellData cell, HexCellData goal)
    {
        if (cell == null) return false;
        if (cell == goal) return true; 

        var tile = cell.tileBehaviour;
        if (tile != null)
        {
            if (!tile.IsWalkable) return false;
            
        }

        return true;
    }

   

    public bool TryFindPath(HexCellData start, HexCellData goal, out List<HexCellData> path)
    {
        path = null;
        if (start == null || goal == null)
            return false;

        var openSet = new List<HexCellData>();
        var closedSet = new HashSet<HexCellData>();
        var cameFrom = new Dictionary<HexCellData, HexCellData>();
        var gScore = new Dictionary<HexCellData, float>();

        gScore[start] = 0f;
        openSet.Add(start);

        while (openSet.Count > 0)
        {
           
            HexCellData current = openSet[0];
            float bestF = GetF(current, gScore, goal);

            for (int i = 1; i < openSet.Count; i++)
            {
                float f = GetF(openSet[i], gScore, goal);
                if (f < bestF)
                {
                    bestF = f;
                    current = openSet[i];
                }
            }

            if (current == goal)
            {
                path = ReconstructPath(cameFrom, current);
                return true;
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (var neighbor in GetNeighbors(current))
            {
                if (closedSet.Contains(neighbor)) continue;
                if (!IsWalkable(neighbor, goal)) continue;

                float tentativeG = gScore[current] + 1f; 

                if (!gScore.TryGetValue(neighbor, out float neighborG) || tentativeG < neighborG)
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }

        return false;
    }

    private float GetF(HexCellData cell, Dictionary<HexCellData, float> gScore, HexCellData goal)
    {
        float g = gScore.TryGetValue(cell, out var val) ? val : Mathf.Infinity;
        float h = HexDistance(cell, goal);
        return g + h;
    }

    private List<HexCellData> ReconstructPath(Dictionary<HexCellData, HexCellData> cameFrom, HexCellData current)
    {
        var path = new List<HexCellData> { current };
        while (cameFrom.TryGetValue(current, out var prev))
        {
            current = prev;
            path.Add(current);
        }
        path.Reverse();
        return path;
    }
}
