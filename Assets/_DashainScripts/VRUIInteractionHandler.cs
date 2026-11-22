using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Handles interaction between OVRCameraRig's pointers and Unity UI elements
/// Use with OVRRaycaster for best results
/// </summary>
public class VRUIInteractionHandler : MonoBehaviour
{
    [SerializeField] private OVRRaycaster ovrRaycaster;
    [SerializeField] private EventSystem eventSystem;

    private void Awake()
    {
        // Find references if not assigned
        if (ovrRaycaster == null)
            ovrRaycaster = FindObjectOfType<OVRRaycaster>();
            
        if (eventSystem == null)
            eventSystem = FindObjectOfType<EventSystem>();
            
        if (ovrRaycaster == null || eventSystem == null)
            Debug.LogError("Missing required components. Please assign OVRRaycaster and EventSystem.");
    }

    // This can be called by your OVRCameraRigInteraction's pointer press events
    public void HandlePointerClick(RaycastHit hit)
    {
        // Use the OVRRaycaster to find UI elements under the hit point
        PointerEventData pointerData = new PointerEventData(eventSystem);
        
        // Convert world space hit to screen space for UI raycasting
        pointerData.position = Camera.main.WorldToScreenPoint(hit.point);
        
        // Process the UI click
        ExecuteEvents.Execute(hit.collider.gameObject, pointerData, ExecuteEvents.pointerClickHandler);
    }
    
    // Optional: Handle hover states for UI elements
    public void HandlePointerEnter(RaycastHit hit)
    {
        PointerEventData pointerData = new PointerEventData(eventSystem);
        pointerData.position = Camera.main.WorldToScreenPoint(hit.point);
        ExecuteEvents.Execute(hit.collider.gameObject, pointerData, ExecuteEvents.pointerEnterHandler);
    }
    
    public void HandlePointerExit(RaycastHit hit)
    {
        PointerEventData pointerData = new PointerEventData(eventSystem);
        pointerData.position = Camera.main.WorldToScreenPoint(hit.point);
        ExecuteEvents.Execute(hit.collider.gameObject, pointerData, ExecuteEvents.pointerExitHandler);
    }
}