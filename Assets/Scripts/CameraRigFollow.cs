using UnityEngine;

public class CameraRigFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // arrastra aquí tu personaje
    [SerializeField] private float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = new Vector3(target.position.x, transform.position.y, target.position.z);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}