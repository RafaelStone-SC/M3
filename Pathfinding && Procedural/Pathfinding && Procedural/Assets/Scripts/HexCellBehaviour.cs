using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class HexCellBehaviour : MonoBehaviour
{
    public HexCellData Data { get; private set; }
    public HexGridRenderer RendererRef { get; private set; }
    public TileBehaviour tileBehaviour { get; private set; }

    private Material[] originalMaterials;
    private Renderer rend;

    public void Setup(HexCellData data, HexGridRenderer renderer)
    {
        Data = data;
        RendererRef = renderer;
        transform.position = data.worldPosition;

        tileBehaviour = GetComponent<TileBehaviour>();
        if (tileBehaviour != null)
        {
            tileBehaviour.Setup();
            data.tileBehaviour = tileBehaviour;
        }
    }

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) originalMaterials = rend.sharedMaterials;
    }

    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        HexSelectionManager.Instance.SelectCell(this);
    }

    public void Highlight(bool on)
    {
        if (rend == null) return;
        if (on)
        {
            var mats = rend.materials;
            for (int i = 0; i < mats.Length; i++) mats[i].color = Color.yellow;
        }
        else
        {
            if (originalMaterials != null)
            {
                rend.sharedMaterials = originalMaterials;
            }
        }
    }
}
