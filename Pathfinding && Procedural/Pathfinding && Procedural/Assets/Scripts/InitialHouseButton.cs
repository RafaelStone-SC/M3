using UnityEngine;

public class InitialHouseButton : MonoBehaviour
{
    
    public BuildingType initialHouseType;

   
    public GameObject rootToHide;
    private void Start()
    {
        if (rootToHide == null)
            rootToHide = gameObject;

        if (BuildManager.Instance != null)
        {
           
            BuildManager.Instance.OnBuildingPlaced += HandleBuildingPlaced;
        }
       
    }

    private void OnDestroy()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.OnBuildingPlaced -= HandleBuildingPlaced;
        }
    }

   
    public void OnClickPlaceInitialHouse()
    {
        if (BuildManager.Instance == null)
        {
            
            return;
        }

        if (initialHouseType == null)
        {
           
            return;
        }

       
        BuildManager.Instance.StartPlacing(initialHouseType);
    }

    private void HandleBuildingPlaced(BuildingType type, GameObject instance)
    {
       

        
        if (type == initialHouseType)
        {
            
            if (rootToHide != null)
                rootToHide.SetActive(false);
        }
      
    }
}
