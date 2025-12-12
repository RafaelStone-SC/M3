using UnityEngine;

public enum ResourceKind
{
    Wood,
    Stone,
    Food,
    Iron,
    Gold
}

public class ResourceNode : MonoBehaviour
{
    [Header("Config")]
    public ResourceKind resourceKind = ResourceKind.Wood;
    public int maxHealth = 3;
    public int currentHealth;
    public int amountPerHarvest = 1; 

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    
    public bool Harvest(int power, out ResourceBundle reward)
    {
        reward = new ResourceBundle();

       
        switch (resourceKind)
        {
            case ResourceKind.Wood:
                reward.wood += amountPerHarvest;
                break;
            case ResourceKind.Stone:
                reward.stone += amountPerHarvest;
                break;
            case ResourceKind.Food:
                reward.food += amountPerHarvest;
                break;
            case ResourceKind.Iron:
                reward.iron += amountPerHarvest;
                break;
            case ResourceKind.Gold:
                reward.gold += amountPerHarvest;
                break;
        }

       
        currentHealth -= power;

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            return true;
        }

        return false;
    }
}
