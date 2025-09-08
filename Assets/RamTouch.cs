using UnityEngine;

public class IncrustarRAM : MonoBehaviour
{
    [SerializeField] Transform socket;         // Posición exacta donde se incrusta
    [SerializeField] float distanciaMaxima = 0.5f; // Distancia de activación
    [SerializeField] bool estaIncrustada = false;
    

    void Update()
    {
        if (estaIncrustada) return;

        float distancia = Vector3.Distance(transform.position, socket.position);

        if (distancia <= distanciaMaxima)
        {
            transform.position = socket.position;
            transform.rotation = socket.rotation;
            estaIncrustada = true;

            // Opcional: desactivar scripts de movimiento
            if (TryGetComponent<TouchControler>(out var control))
            {
                control.enabled = false;
            }

            // Opcional: activar sonido o efecto visual
            Debug.Log("RAM incrustada correctamente.");
        }
    }
   
}
