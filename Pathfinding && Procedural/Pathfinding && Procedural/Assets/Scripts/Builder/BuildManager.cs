using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class BuildManager : MonoBehaviour
{

    public static BuildManager Instance { get; private set; }

    public Action<BuildingType, GameObject> OnBuildingPlaced;

    
    public LayerMask tileLayerMask;

    private BuildingType currentBuildingType;
    private GameObject currentGhost;
    private bool currentGhostIsValid;
    private TileBehaviour currentTile;
   

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (currentBuildingType == null || currentGhost == null)
            return;

       
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        UpdateGhostPositionAndValidity();

       
        if (Input.GetMouseButtonDown(0))
        {
            if (currentGhostIsValid && currentTile != null)
            {
                PlaceBuilding();
            }
        }

        
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            CancelBuildMode();
        }
    }

    public void StartPlacing(BuildingType buildingType)
    {
       
        if (GameResourceManager.Instance != null && buildingType.cost != null)
        {
            if (!GameResourceManager.Instance.CanAfford(buildingType.cost))
            {
                
                return;
            }
        }

        CancelBuildMode();

        currentBuildingType = buildingType;

        
        currentGhost = Instantiate(buildingType.ghostValidPrefab);
        currentGhostIsValid = true;

        
        foreach (var col in currentGhost.GetComponentsInChildren<Collider>())
        {
            Destroy(col);
        }
    }

    private void UpdateGhostPositionAndValidity()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 500f, tileLayerMask))
        {
            var tile = hit.collider.GetComponentInParent<TileBehaviour>();
            if (tile != null)
            {
                currentTile = tile;
                currentGhost.transform.position = tile.transform.position;

                bool canBuild = CanBuildOnTile(tile);

                if (canBuild != currentGhostIsValid)
                {
                    SwapGhostModel(canBuild);
                }
            }
            else
            {
                currentTile = null;
                currentGhost.SetActive(false);
            }
        }
        else
        {
            currentTile = null;
            currentGhost.SetActive(false);
        }
    }

    private bool CanBuildOnTile(TileBehaviour tile)
    {
        if (tile == null) return false;
        if (tile.IsOccupied) return false;

        if (currentBuildingType.requiresClearTile)
        {
            
            if (tile.HasBlockingObjects(includeDecoracao: true))
                return false;
        }

        return true;
    }

    private void SwapGhostModel(bool newIsValid)
    {
        if (currentGhost != null)
        {
            Destroy(currentGhost);
        }

        var prefab = newIsValid
            ? currentBuildingType.ghostValidPrefab
            : currentBuildingType.ghostInvalidPrefab;

        currentGhost = Instantiate(prefab);
        currentGhostIsValid = newIsValid;

       
        foreach (var col in currentGhost.GetComponentsInChildren<Collider>())
        {
            Destroy(col);
        }

        
        if (currentTile != null)
        {
            currentGhost.transform.position = currentTile.transform.position;
            currentGhost.SetActive(true);
        }
    }

    private void PlaceBuilding()
    {
        if (currentTile == null || !currentGhostIsValid) return;

        
        if (GameResourceManager.Instance != null && currentBuildingType.cost != null)
        {
            if (!GameResourceManager.Instance.TrySpend(currentBuildingType.cost))
            {
               
                return;
            }
        }

        GameObject go = Instantiate(
            currentBuildingType.prefabReal,
            currentTile.transform.position,
            Quaternion.identity
        );

        currentTile.IsOccupied = true;

        OnBuildingPlaced?.Invoke(currentBuildingType, go);

        CancelBuildMode();
    }

    private void CancelBuildMode()
    {
        currentBuildingType = null;
        currentTile = null;
        if (currentGhost != null)
        {
            Destroy(currentGhost);
            currentGhost = null;
        }
    }
}
