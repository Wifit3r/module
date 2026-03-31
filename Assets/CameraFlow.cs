using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Налаштування камери")]
    public Transform target;               // Об'єкт, за яким слідкує камера (наш орел)
    public Vector3 offset = new Vector3(0f, 3f, -8f); // Зсув камери відносно орла
    public float smoothSpeed = 5f;         // Плавність руху
    public float rotationSpeed = 3f;       // Плавність повороту

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + target.TransformDirection(offset);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Плавний поворот камери туди, куди і об'єкт (трохи вище/нижче в залежності від нахилу орла)
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position, target.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSpeed * Time.deltaTime);
    }
}
