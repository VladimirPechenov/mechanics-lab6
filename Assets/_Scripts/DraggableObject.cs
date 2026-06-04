using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private float dragLift = 0.35f;
    [SerializeField] private float slotSearchRadius = 1.15f;

    private Camera mainCamera;
    private Renderer itemRenderer;
    private Material originalMaterial;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private Vector3 dragOffset;
    private Plane dragPlane;
    private bool isDragging;
    private bool isLocked;

    private void Awake()
    {
        mainCamera = Camera.main;
        itemRenderer = GetComponent<Renderer>();
        if (itemRenderer != null)
        {
            originalMaterial = itemRenderer.sharedMaterial;
        }

        homePosition = transform.position;
        homeRotation = transform.rotation;
    }

    private void OnMouseEnter()
    {
        if (!isLocked)
        {
            SetHighlight(true);
        }
    }

    private void OnMouseExit()
    {
        if (!isDragging)
        {
            SetHighlight(false);
        }
    }

    private void OnMouseDown()
    {
        if (isLocked || mainCamera == null)
        {
            return;
        }

        isDragging = true;
        SetHighlight(true);

        homePosition = transform.position;
        homeRotation = transform.rotation;
        dragPlane = new Plane(Vector3.up, homePosition + Vector3.up * dragLift);

        if (TryGetMouseWorldPoint(out Vector3 mouseWorld))
        {
            dragOffset = transform.position - mouseWorld;
            dragOffset.y = 0f;
        }
    }

    private void OnMouseUp()
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;
        SetHighlight(false);

        Slot targetSlot = FindCompatibleSlot();
        if (targetSlot != null)
        {
            targetSlot.PlaceItem(this);
        }
        else
        {
            ReturnHome();
        }
    }

    private void Update()
    {
        if (!isDragging || !TryGetMouseWorldPoint(out Vector3 mouseWorld))
        {
            return;
        }

        Vector3 targetPosition = mouseWorld + dragOffset;
        targetPosition.y = homePosition.y + dragLift;
        transform.position = targetPosition;
    }

    private bool TryGetMouseWorldPoint(out Vector3 worldPoint)
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (dragPlane.Raycast(ray, out float distance))
        {
            worldPoint = ray.GetPoint(distance);
            return true;
        }

        worldPoint = transform.position;
        return false;
    }

    private Slot FindCompatibleSlot()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, slotSearchRadius);
        Slot closestSlot = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Slot slot = hit.GetComponentInParent<Slot>();
            if (slot == null || !slot.CanAccept(gameObject))
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, slot.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestSlot = slot;
            }
        }

        return closestSlot;
    }

    public void LockInPlace()
    {
        isLocked = true;
        isDragging = false;
        SetHighlight(false);
        enabled = false;
    }

    private void ReturnHome()
    {
        transform.SetPositionAndRotation(homePosition, homeRotation);
    }

    private void SetHighlight(bool value)
    {
        if (itemRenderer == null || highlightMaterial == null)
        {
            return;
        }

        itemRenderer.sharedMaterial = value ? highlightMaterial : originalMaterial;
    }
}
