using UnityEngine;
using UnityEngine.UI;

public class WorkerUIController : MonoBehaviour
{
    public static WorkerUIController Instance { get; private set; }

   
    public GameObject professionPanel;
    public GameObject actionsPanel;

    
    public Text workerNameText;
    public Text professionText;

    private WorkerBehaviour currentWorker;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        HideAll();
    }

    public void ShowFor(WorkerBehaviour worker)
    {
        currentWorker = worker;
        if (currentWorker == null)
        {
            HideAll();
            return;
        }

        if (workerNameText != null)
            workerNameText.text = currentWorker.workerName;

        if (professionText != null)
            professionText.text = currentWorker.profession.ToString();

        if (currentWorker.profession == WorkerProfession.None)
        {
            
            if (professionPanel != null) professionPanel.SetActive(true);
            if (actionsPanel != null) actionsPanel.SetActive(false);
        }
        else
        {
           
            if (professionPanel != null) professionPanel.SetActive(false);
            if (actionsPanel != null) actionsPanel.SetActive(true);
        }
    }

    public void HideAll()
    {
        if (professionPanel != null) professionPanel.SetActive(false);
        if (actionsPanel != null) actionsPanel.SetActive(false);
        currentWorker = null;
    }

  

    public void OnSelectLumberjack()
    {
        SetProfession(WorkerProfession.Lumberjack);
    }

    public void OnSelectMiner()
    {
        SetProfession(WorkerProfession.Miner);
    }

    public void OnSelectFoodCollector()
    {
        SetProfession(WorkerProfession.FoodCollector);
    }

    public void OnSelectHunter()
    {
        SetProfession(WorkerProfession.Hunter);
    }

    public void OnSelectStoneCollector()
    {
        SetProfession(WorkerProfession.StoneCollector);
    }

    public void OnSelectIronCollector()
    {
        SetProfession(WorkerProfession.IronCollector);
    }

    public void OnSelectCleaner()
    {
        SetProfession(WorkerProfession.Cleaner);
    }

    private void SetProfession(WorkerProfession prof)
    {
        if (currentWorker == null) return;
        currentWorker.SetProfession(prof);
        if (professionText != null)
            professionText.text = currentWorker.profession.ToString();

        
        if (professionPanel != null) professionPanel.SetActive(false);
        if (actionsPanel != null) actionsPanel.SetActive(true);
    }

    

    public void OnClickWork()
    {
        if (currentWorker == null) return;
        currentWorker.CommandWork();
    }

    public void OnClickRest()
    {
        if (currentWorker == null) return;
        currentWorker.CommandRest();
    }

    public void OnClickEat()
    {
        if (currentWorker == null) return;
        currentWorker.CommandEat();
    }

    public void OnClickCleanTile()
    {
        if (currentWorker == null)
        {
           
            return;
        }

        currentWorker.CommandCleanTile();
    }

    public void OnClickUpgradeMoveSpeed()
    {
        if (currentWorker == null) return;
        currentWorker.UpgradeMoveSpeed();
    }

    public void OnClickUpgradeWork()
    {
        if (currentWorker == null) return;
        currentWorker.UpgradeWorkEfficiency();
    }

    public void OnClickClose()
    {
        HideAll();
    }
}
