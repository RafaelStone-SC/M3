using System.Collections.Generic;
using UnityEngine;

public class TileBehaviour : MonoBehaviour
{
    public List<ResourceNode> recursos = new();
    public List<GameObject> obstaculos = new();
    public List<GameObject> decoracoes = new();

    
    public bool IsWalkable = true;

    public bool IsOccupied { get; set; }

    public void Setup()
    {
        Transform recursoFolder = transform.Find("Recurso");
        if (recursoFolder != null)
        {
            foreach (Transform child in recursoFolder)
            {
                if (!child.TryGetComponent<ResourceNode>(out var rn))
                {
                    rn = child.gameObject.AddComponent<ResourceNode>();
                }
                recursos.Add(rn);
            }
        }

        Transform obstaculoFolder = transform.Find("Obstaculo");
        if (obstaculoFolder != null)
        {
            foreach (Transform child in obstaculoFolder)
            {
                obstaculos.Add(child.gameObject);
            }
        }

        Transform decorFolder = transform.Find("Decoracao");
        if (decorFolder != null)
        {
            foreach (Transform child in decorFolder)
            {
                decoracoes.Add(child.gameObject);
            }
        }
    }

    public bool HasBlockingObjects(bool includeDecoracao = false)
    {
        if (recursos.Count > 0) return true;
        if (obstaculos.Count > 0) return true;
        if (includeDecoracao && decoracoes.Count > 0) return true;
        return false;
    }
}
