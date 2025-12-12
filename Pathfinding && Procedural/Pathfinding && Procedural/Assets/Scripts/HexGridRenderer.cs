using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HexGridGenerator))]
public class HexGridRenderer : MonoBehaviour
{
    public Transform tileRoot;
    public int BatchSize = 100;

    HexGridGenerator generator;

    private void Awake()
    {
        generator = GetComponent<HexGridGenerator>();
        if (tileRoot == null)
        {
            var go = new GameObject("Tiles");
            go.transform.SetParent(transform);
            tileRoot = go.transform;
            tileRoot.localPosition = Vector3.zero;
        }
    }

    private void Start()
    {
        StartCoroutine(WaitAndSpawn());
    }

    private IEnumerator WaitAndSpawn()
    {
        while (generator != null && generator.Cells.Count == 0)
            yield return null;

        var cells = generator.Cells;

        int count = 0;
        foreach (var c in cells)
        {
            var ttype = c.terrainType;
            if (ttype != null && ttype.BasePrefab != null)
            {
                var inst = Instantiate(ttype.BasePrefab, c.worldPosition, Quaternion.identity, tileRoot);
                inst.name = $"Hex_{c.q}_{c.r}";

                inst.transform.localScale = Vector3.one;

                var behaviour = inst.GetComponentInChildren<HexCellBehaviour>();
                if (behaviour != null)
                {
                    behaviour.Setup(c, this);
                }
            }

            count++;
            if (count % BatchSize == 0) yield return null;
        }

        
    }
}
