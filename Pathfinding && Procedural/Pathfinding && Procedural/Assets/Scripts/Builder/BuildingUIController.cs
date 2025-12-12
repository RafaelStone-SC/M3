using UnityEngine;

public class BuildingUIController : MonoBehaviour
{

    public static BuildingUIController Instance { get; private set; }

    
    public GameObject initialHousePanel;

   
    public BuildingType initialHouseType;
    public BuildingType towerType;
    public BuildingType foodTentType;      
    public BuildingType restHouseType;     
    public BuildingType forgeTentType;    

   
    public GameObject workerPrefab;        
    public Transform workerSpawnParent;
    public ResourceBundle workerCost;

    private BuildingBehaviour currentBuilding;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (initialHousePanel != null)
            initialHousePanel.SetActive(false);
    }

    public void ShowFor(BuildingBehaviour building)
    {
        currentBuilding = building;

        
        if (building.buildingType == initialHouseType && building.isInitialHouse)
        {
            if (initialHousePanel != null)
                initialHousePanel.SetActive(true);
        }
        else
        {
         
        }
    }

    public void HideAll()
    {
        if (initialHousePanel != null)
            initialHousePanel.SetActive(false);

        currentBuilding = null;
    }

    

    public void OnClickBuildTower()
    {
        StartPlacingFromUI(towerType);
    }

    public void OnClickBuildFoodTent()
    {
        StartPlacingFromUI(foodTentType);
    }

    public void OnClickBuildRestHouse()
    {
        StartPlacingFromUI(restHouseType);
    }

    public void OnClickBuildForgeTent()
    {
        StartPlacingFromUI(forgeTentType);
    }

    public void OnClickBuyWorker()
    {
        if (workerPrefab == null)
        {
           
            return;
        }

        if (currentBuilding == null)
        {
           
            return;
        }

       
        if (GameResourceManager.Instance != null && workerCost != null)
        {
            if (!GameResourceManager.Instance.TrySpend(workerCost))
            {
                
                return;
            }
        }

        Vector3 spawnPos = currentBuilding.transform.position + currentBuilding.transform.forward * 5f;
        GameObject worker = Instantiate(workerPrefab, spawnPos, Quaternion.identity,
            workerSpawnParent != null ? workerSpawnParent : null);

        

        
    }

    public void OnClickClosePanel()
    {
        HideAll();
    }

   

    private void StartPlacingFromUI(BuildingType type)
    {
        if (type == null)
        {
           
            return;
        }

        if (BuildManager.Instance == null)
        {
           
            return;
        }

        BuildManager.Instance.StartPlacing(type);
        HideAll();
    }
}
