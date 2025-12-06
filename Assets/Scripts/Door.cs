using UnityEngine;

public class Door : MonoBehaviour
{
    private bool isOpen = false;
    private float rotationSpeed = 2f; // Velocidad de rotación
    private float targetRotation = 0f; // Ángulo objetivo
    private float initialRotation = 0f; // Ángulo inicial
    private float openAngle = 90f; // Ángulo de apertura (90 grados para abrir horizontal)

    void Start()
    {
        // Guardamos el ángulo inicial de la bisagra
        initialRotation = transform.localEulerAngles.z;
        targetRotation = initialRotation;
    }

    void Update()
    {
        // Interpolamos la rotación hacia el objetivo
        float currentRotation = transform.localEulerAngles.z;
        float newRotation = Mathf.LerpAngle(currentRotation, targetRotation, rotationSpeed * Time.deltaTime);
        transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, newRotation);
    }

    public void OpenDoor()
    {
        if (!isOpen)
        {
            isOpen = true;
            // Rota la bisagra en el eje Z (la puerta hija se levanta estilo garaje)
            targetRotation = initialRotation + openAngle;
        }
        else
        {
            isOpen = false;
            targetRotation = initialRotation; // Vuelve a la posición inicial
        }
    }
}
