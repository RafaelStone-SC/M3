using UnityEngine;

public class BuildButton : MonoBehaviour
{
    public BuildingType buildingType;

    public void OnClickBuild()
    {
        if (BuildManager.Instance != null && buildingType != null)
        {
            BuildManager.Instance.StartPlacing(buildingType);
        }
    }
}
