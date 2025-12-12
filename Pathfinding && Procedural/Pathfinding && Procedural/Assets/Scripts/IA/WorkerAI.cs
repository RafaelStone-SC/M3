using System.Collections.Generic;
using UnityEngine;

public class WorkerAI : MonoBehaviour
{
    public enum WorkerOrder
    {
        None,
        CleanTile,
        Work,
        Rest,
        Eat
    }

    private WorkerBehaviour worker;

    private WorkerOrder currentOrder = WorkerOrder.None;
    private HexCellData currentTargetCell;
    public float rotationSpeed = 1000f;
    private Transform visualRoot;

    public float harvestInterval = 1f;
    private float harvestTimer = 0f;

    private List<HexCellData> currentPath;
    private int pathIndex;

    private void Awake()
    {
        worker = GetComponent<WorkerBehaviour>();
        visualRoot = worker != null && worker.visualRoot != null ? worker.visualRoot : transform;

    }

    private void Update()
    {
        float dt = Time.deltaTime;

        switch (currentOrder)
        {
            case WorkerOrder.CleanTile:
                UpdateCleanTile(dt);
                break;

            case WorkerOrder.Work:
                UpdateWork(dt);
                break;

            case WorkerOrder.Rest:
                // depois
                break;

            case WorkerOrder.Eat:
                // depois
                break;

            case WorkerOrder.None:
            default:
                break;
        }
    }

    private void UpdateWork(float dt)
    {
        if (worker == null)
        {
            currentOrder = WorkerOrder.None;
            return;
        }

        
        if (currentTargetCell == null || currentTargetCell.tileBehaviour == null)
        {
            if (!FindWorkTargetForProfession())
            {
                
                currentOrder = WorkerOrder.None;
                currentTargetCell = null;
                currentPath = null;
                pathIndex = 0;
                
                return;
            }

            currentPath = null;
            pathIndex = 0;
            harvestTimer = 0f;
        }

       
        var tile = currentTargetCell.tileBehaviour;

       
        if (currentPath == null || currentPath.Count == 0)
        {
            ComputePathToTarget();
        }

       
        Vector3 targetPos;

        if (currentPath != null && pathIndex < currentPath.Count)
        {
            targetPos = currentPath[pathIndex].worldPosition;
        }
        else
        {
            targetPos = currentTargetCell.worldPosition;
        }

        targetPos.y = transform.position.y;

        float speed = worker != null ? worker.GetCurrentMoveSpeed() : 3f;

        Vector3 oldPos = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * dt);

       
        Vector3 moveDir = transform.position - oldPos;
        moveDir.y = 0f;
        if (moveDir.sqrMagnitude > 0.0001f && visualRoot != null)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            visualRoot.rotation = Quaternion.Slerp(
                visualRoot.rotation,
                targetRot,
                rotationSpeed * dt
            );
        }

        float dist = Vector3.Distance(transform.position, targetPos);

       
        if (dist > 0.05f)
        {
            return;
        }

        
        if (currentPath != null && pathIndex < currentPath.Count - 1)
        {
            pathIndex++;
            return;
        }

       

        
        if (!HasMatchingResourceOnTile(tile))
        {
            currentTargetCell = null;
            currentPath = null;
            pathIndex = 0;
            return; 
        }

       
        harvestTimer -= dt;
        if (harvestTimer <= 0f)
        {
            HarvestCurrentTile();
            harvestTimer = harvestInterval;
        }
    }
    private bool HasMatchingResourceOnTile(TileBehaviour tile)
    {
        if (tile == null || tile.recursos == null) return false;
        foreach (var rn in tile.recursos)
        {
            if (rn == null) continue;
            if (DoesProfessionGather(worker.profession, rn.resourceKind))
                return true;
        }
        return false;
    }



    public void OrderCleanTile(HexCellData targetCell)
    {
        currentTargetCell = targetCell;
        currentOrder = WorkerOrder.CleanTile;
        currentPath = null;
        pathIndex = 0;

        
    }

    public void OrderWork()
    {
        currentOrder = WorkerOrder.Work;
        currentTargetCell = null;
        currentPath = null;
        pathIndex = 0;
        harvestTimer = 0f;

    }

    public void OrderRest()
    {
        currentOrder = WorkerOrder.Rest;
        currentPath = null;
        pathIndex = 0;
       
    }

    public void OrderEat()
    {
        currentOrder = WorkerOrder.Eat;
        currentPath = null;
        pathIndex = 0;
        
    }



    private void UpdateCleanTile(float dt)
    {
        if (currentTargetCell == null)
        {
           
            currentOrder = WorkerOrder.None;
            return;
        }

        
        Vector3 targetPos;
        if (currentPath != null && pathIndex < currentPath.Count)
        {
            targetPos = currentPath[pathIndex].worldPosition;
        }
        else
        {
            targetPos = currentTargetCell.worldPosition;
        }

        targetPos.y = transform.position.y;

        float speed = worker != null ? worker.GetCurrentMoveSpeed() : 3f;

        
        Vector3 oldPos = transform.position;

       
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * dt);

       
        Vector3 moveDir = transform.position - oldPos;
        moveDir.y = 0f;

        if (moveDir.sqrMagnitude > 0.0001f && visualRoot != null)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.LookRotation(moveDir);
        }

        float dist = Vector3.Distance(transform.position, targetPos);
        if (dist > 0.05f)
        {
            return; 
        }

        
        if (currentPath != null && pathIndex < currentPath.Count - 1)
        {
            pathIndex++;
            return;
        }

       
        CleanCurrentTile();
        currentOrder = WorkerOrder.None;
        currentTargetCell = null;
        currentPath = null;
        pathIndex = 0;
    }
    private bool DoesProfessionGather(WorkerProfession prof, ResourceKind kind)
    {
        switch (prof)
        {
            case WorkerProfession.Lumberjack:
                return kind == ResourceKind.Wood;

            case WorkerProfession.StoneCollector:
                return kind == ResourceKind.Stone;

            case WorkerProfession.Miner:
                return kind == ResourceKind.Iron || kind == ResourceKind.Gold;

            case WorkerProfession.IronCollector:
                return kind == ResourceKind.Iron;

            case WorkerProfession.FoodCollector:
            case WorkerProfession.Hunter:
                return kind == ResourceKind.Food;

            default:
                return false;
        }
    }
    private bool FindWorkTargetForProfession()
    {
        if (worker == null)
        {
            Debug.LogWarning("[WorkerAI] worker is null in FindWorkTargetForProfession");
            return false;
        }

        var pf = HexPathfinding.Instance;
        if (pf == null || pf.GridGenerator == null || pf.GridGenerator.Cells == null)
        {
            Debug.LogWarning("[WorkerAI] HexPathfinding or GridGenerator not ready.");
            return false;
        }

        var cells = pf.GridGenerator.Cells;
        if (cells.Count == 0) return false;

        HexCellData bestCell = null;
        float bestDist = float.MaxValue;
        Vector3 myPos = transform.position;

        foreach (var cell in cells)
        {
            if (cell.tileBehaviour == null) continue;
            var tile = cell.tileBehaviour;

            if (tile.recursos == null || tile.recursos.Count == 0) continue;

            bool hasMatchingResource = false;
            foreach (var rn in tile.recursos)
            {
                if (rn == null) continue;
                if (DoesProfessionGather(worker.profession, rn.resourceKind))
                {
                    hasMatchingResource = true;
                    break;
                }
            }
            if (!hasMatchingResource) continue;

            float d = (cell.worldPosition - myPos).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                bestCell = cell;
            }
        }

        if (bestCell == null)
        {
            
            return false;
        }

        currentTargetCell = bestCell;
        return true;
    }

    private void HarvestCurrentTile()
    {
        if (currentTargetCell == null || currentTargetCell.tileBehaviour == null || worker == null)
        {
           
            return;
        }

        var tile = currentTargetCell.tileBehaviour;

        ResourceNode chosen = null;
        if (tile.recursos != null)
        {
            foreach (var rn in tile.recursos)
            {
                if (rn == null) continue;
                if (DoesProfessionGather(worker.profession, rn.resourceKind))
                {
                    chosen = rn;
                    break;
                }
            }
        }

        if (chosen == null)
        {
           
            return;
        }

        if (GameResourceManager.Instance == null)
        {
            
            return;
        }

        int power = Mathf.Max(1, Mathf.RoundToInt(worker.GetCurrentWorkEfficiency()));

        if (chosen.Harvest(power, out ResourceBundle reward))
        {
           
            tile.recursos.Remove(chosen);
        }

        GameResourceManager.Instance.AddResources(reward);

        
    }

    private void ComputePathToTarget()
    {
        var pf = HexPathfinding.Instance;
        if (pf == null)
        {
            
            return;
        }

        var startCell = pf.GetClosestCell(transform.position);
        if (startCell == null)
        {
        
            return;
        }

        if (!pf.TryFindPath(startCell, currentTargetCell, out var path) || path == null || path.Count == 0)
        {
          
            return;
        }

        currentPath = path;
        pathIndex = 0;
       
    }

    private void CleanCurrentTile()
    {
        if (currentTargetCell == null)
        {
           
            return;
        }

        if (currentTargetCell.tileBehaviour == null)
        {
           
            return;
        }

        var tile = currentTargetCell.tileBehaviour;

       
        foreach (var r in tile.recursos)
        {
            if (r != null)
                Destroy(r.gameObject);
        }
        tile.recursos.Clear();

       
        foreach (var o in tile.obstaculos)
        {
            if (o != null)
                Destroy(o.gameObject);
        }
        tile.obstaculos.Clear();

       
        foreach (var d in tile.decoracoes)
        {
            if (d != null)
                Destroy(d.gameObject);
        }
        tile.decoracoes.Clear();

       
    }
}
