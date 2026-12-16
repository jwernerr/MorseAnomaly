using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    //decoupled because having an fps camera on a rigidbody apparently can cause issues and im not 100% sure if the charactercontroller component could trigger that too
    public Transform cameraPosition;
    public Transform playerCameraPosition;
    void Update()
    {
        transform.position = cameraPosition.position;
    }

    public void SetCameraPosition(Transform _cameraPosition)
    {
        cameraPosition = _cameraPosition;
    }
}
