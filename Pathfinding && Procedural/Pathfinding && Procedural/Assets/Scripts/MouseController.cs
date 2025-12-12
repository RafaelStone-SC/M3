using UnityEngine;
using System;

public class MouseController : MonoBehaviour
{
    public static MouseController Instance { get; private set; }
    public Action<RaycastHit> OnLeftClick;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var cam = Camera.main;
            if (cam == null) return;
            Ray r = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(r, out RaycastHit hit, 200f))
            {
                OnLeftClick?.Invoke(hit);
            }
        }
    }
}
