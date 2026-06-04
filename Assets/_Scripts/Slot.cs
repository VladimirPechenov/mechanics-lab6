using UnityEngine;
using UnityEngine.Events;

public class Slot : MonoBehaviour
{
    [SerializeField] private string requiredTag;
    [SerializeField] private Transform snapPoint;
    [SerializeField] private bool isAvailable = true;
    [SerializeField] private Material availableMaterial;
    [SerializeField] private Material unavailableMaterial;
    [SerializeField] private Material occupiedMaterial;

    public UnityEvent onItemPlaced = new UnityEvent();

    private Renderer slotRenderer;
    private bool isOccupied;

    public string RequiredTag => requiredTag;
    public bool IsOccupied => isOccupied;

    private void Awake()
    {
        slotRenderer = GetComponent<Renderer>();
        RefreshVisual();
    }

    public bool CanAccept(GameObject item)
    {
        return isAvailable
            && !isOccupied
            && !string.IsNullOrWhiteSpace(requiredTag)
            && item.CompareTag(requiredTag);
    }

    public void PlaceItem(DraggableObject item)
    {
        if (item == null || !CanAccept(item.gameObject))
        {
            return;
        }

        isOccupied = true;
        Transform target = snapPoint != null ? snapPoint : transform;
        item.transform.SetPositionAndRotation(target.position, target.rotation);
        item.LockInPlace();
        RefreshVisual();
        onItemPlaced.Invoke();
    }

    public void SetAvailable(bool value)
    {
        if (isOccupied)
        {
            return;
        }

        isAvailable = value;
        RefreshVisual();
    }

    private void RefreshVisual()
    {
        if (slotRenderer == null)
        {
            slotRenderer = GetComponent<Renderer>();
        }

        if (slotRenderer == null)
        {
            return;
        }

        if (isOccupied && occupiedMaterial != null)
        {
            slotRenderer.sharedMaterial = occupiedMaterial;
        }
        else if (!isAvailable && unavailableMaterial != null)
        {
            slotRenderer.sharedMaterial = unavailableMaterial;
        }
        else if (availableMaterial != null)
        {
            slotRenderer.sharedMaterial = availableMaterial;
        }
    }
}
