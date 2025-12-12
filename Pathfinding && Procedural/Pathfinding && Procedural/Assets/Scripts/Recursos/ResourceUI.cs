using UnityEngine;
using UnityEngine.UI;

public class ResourceUI : MonoBehaviour
{
    public Text woodText;
    public Text stoneText;
    public Text foodText;
    public Text ironText;
    public Text goldText;

    private bool isSubscribed = false;

    private void Start()
    {
        TrySubscribe();
        Refresh();
    }

    private void OnEnable()
    {
        TrySubscribe();
        Refresh();
    }

    private void OnDisable()
    {
        if (GameResourceManager.Instance != null && isSubscribed)
        {
            GameResourceManager.Instance.OnResourcesChanged -= Refresh;
            isSubscribed = false;
        }
    }

    private void TrySubscribe()
    {
        var mgr = GameResourceManager.Instance;

        if (mgr == null)
        {
        
            mgr = FindObjectOfType<GameResourceManager>();
            
        }

        if (mgr != null && !isSubscribed)
        {
            mgr.OnResourcesChanged += Refresh;
            isSubscribed = true;
        }
    }

    public void Refresh()
    {
        var mgr = GameResourceManager.Instance ?? FindObjectOfType<GameResourceManager>();
        if (mgr == null) return;

        if (woodText != null) woodText.text = mgr.wood.ToString();
        if (stoneText != null) stoneText.text = mgr.stone.ToString();
        if (foodText != null) foodText.text = mgr.food.ToString();
        if (ironText != null) ironText.text = mgr.iron.ToString();
        if (goldText != null) goldText.text = mgr.gold.ToString();
    }
}
