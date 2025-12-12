using System;
using UnityEngine;

[System.Serializable]
public class ResourceBundle
{
    public int wood;
    public int stone;
    public int food;
    public int iron;
    public int gold;
}

public class GameResourceManager : MonoBehaviour
{
    public static GameResourceManager Instance { get; private set; }

    
    public int wood;
    public int stone;
    public int food;
    public int iron;
    public int gold;

    public Action OnResourcesChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    
    public bool CanAfford(ResourceBundle cost)
    {
        if (cost == null) return true;

        if (wood < cost.wood) return false;
        if (stone < cost.stone) return false;
        if (food < cost.food) return false;
        if (iron < cost.iron) return false;
        if (gold < cost.gold) return false;

        return true;
    }

    public bool TrySpend(ResourceBundle cost)
    {
        if (!CanAfford(cost)) return false;

        wood -= cost.wood;
        stone -= cost.stone;
        food -= cost.food;
        iron -= cost.iron;
        gold -= cost.gold;

        OnResourcesChanged?.Invoke();
        return true;
    }

    public void AddResources(ResourceBundle gain)
    {
        if (gain == null) return;

        wood += gain.wood;
        stone += gain.stone;
        food += gain.food;
        iron += gain.iron;
        gold += gain.gold;

        OnResourcesChanged?.Invoke();
    }

   
    public void AddWood(int amount) { wood += amount; OnResourcesChanged?.Invoke(); }
    public void AddStone(int amount) { stone += amount; OnResourcesChanged?.Invoke(); }
    public void AddFood(int amount) { food += amount; OnResourcesChanged?.Invoke(); }
    public void AddIron(int amount) { iron += amount; OnResourcesChanged?.Invoke(); }
    public void AddGold(int amount) { gold += amount; OnResourcesChanged?.Invoke(); }
}
