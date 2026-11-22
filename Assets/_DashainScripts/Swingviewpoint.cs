using UnityEngine;

public class XRMoveToSwing : MonoBehaviour
{
    public Transform swingViewPoint;
    public Transform xrRig;

    public void MoveRigToSwing()
    {
        if (swingViewPoint != null && xrRig != null)
        {
            Vector3 headOffset = xrRig.position - Camera.main.transform.position;
            xrRig.position = swingViewPoint.position + headOffset;
        }
    }
}
