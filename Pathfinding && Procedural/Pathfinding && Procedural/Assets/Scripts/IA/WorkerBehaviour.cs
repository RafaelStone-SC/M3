using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(WorkerAI))]
public class WorkerBehaviour : MonoBehaviour
{
   
    public string workerName = "Worker";
    public WorkerProfession profession = WorkerProfession.None;

    public Transform visualRoot;


    public float baseMoveSpeed = 3f;
    public int moveSpeedLevel = 0;

  
    public float baseWorkEfficiency = 1f;
    public int workEfficiencyLevel = 0;

    
    public float hunger = 0f;
    public float fatigue = 0f;

    private WorkerAI ai;

    private void Awake()
    {
        ai = GetComponent<WorkerAI>();
    }

    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        WorkerUIController.Instance?.ShowFor(this);
    }

    public void SetProfession(WorkerProfession newProfession)
    {
        profession = newProfession;
        
    }

    public float GetCurrentMoveSpeed()
    {
        return baseMoveSpeed + moveSpeedLevel * 0.5f;
    }

    public float GetCurrentWorkEfficiency()
    {
        return baseWorkEfficiency + workEfficiencyLevel * 0.5f;
    }

    

    public void CommandWork()
    {
       
        ai?.OrderWork();
    }

    public void CommandRest()
    {
       
        ai?.OrderRest();
    }

    public void CommandEat()
    {
       
        ai?.OrderEat();
    }

    public void CommandCleanTile()
    {
        if (ai == null)
        {
           
            return;
        }

        var selectionMgr = HexSelectionManager.Instance;
        if (selectionMgr == null)
        {
           
            return;
        }

        var selectedCell = selectionMgr.SelectedCell;
        if (selectedCell == null)
        {
           
            return;
        }

        if (selectedCell.Data == null)
        {
           
            return;
        }

        var tile = selectedCell.Data.tileBehaviour;
        if (tile == null)
        {
            tile = selectedCell.GetComponentInChildren<TileBehaviour>();
            selectedCell.Data.tileBehaviour = tile;
        }

        if (tile == null)
        {
           
            return;
        }

        
        ai.OrderCleanTile(selectedCell.Data);
    }

    public void UpgradeMoveSpeed()
    {
        moveSpeedLevel++;
       
    }

    public void UpgradeWorkEfficiency()
    {
        workEfficiencyLevel++;
        
    }
}
