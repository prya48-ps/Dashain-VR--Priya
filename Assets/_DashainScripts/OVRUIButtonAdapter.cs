using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Adapts a standard Unity UI Button to work with OVR interaction system
/// Attach this to each Button in your canvas that needs VR interaction
/// </summary>
public class OVRUIButtonAdapter : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button targetButton;
    
    private void Awake()
    {
        if (targetButton == null)
            targetButton = GetComponent<Button>();
            
        if (targetButton == null)
            Debug.LogError("Target Button not assigned on OVRUIButtonAdapter");
    }
    
    // Called by Unity's EventSystem or our custom VRUIInteractionHandler
    public void OnPointerClick(PointerEventData eventData)
    {
        if (targetButton.interactable)
            targetButton.onClick.Invoke();
    }
    
    // Handle hover states
    public void OnPointerEnter(PointerEventData eventData)
    {
        // You could add visual feedback here if desired
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        // Reset visual feedback here if needed
    }
}