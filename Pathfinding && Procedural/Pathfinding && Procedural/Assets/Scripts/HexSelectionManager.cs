using UnityEngine;

public class HexSelectionManager : MonoBehaviour
{
    public static HexSelectionManager Instance { get; private set; }

    private HexCellBehaviour selected;

    public HexCellBehaviour SelectedCell => selected;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    public void SelectCell(HexCellBehaviour cell)
    {
        if (selected != null) selected.Highlight(false);
        selected = cell;
        if (selected != null) selected.Highlight(true);

        Debug.Log($"Selected cell: q={selected?.Data.q}, r={selected?.Data.r}");
    }
}
