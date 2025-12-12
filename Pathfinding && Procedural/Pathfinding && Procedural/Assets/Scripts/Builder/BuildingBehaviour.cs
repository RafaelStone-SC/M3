using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class BuildingBehaviour : MonoBehaviour
{
    public BuildingType buildingType;

    
    public bool isInitialHouse;

    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        BuildingUIController.Instance?.ShowFor(this);
    }
}
