using UnityEngine;

public class IncrustarRAM : MonoBehaviour
{
    [SerializeField] Transform socket;         
    [SerializeField] float distanciaMaxima = 0.5f; 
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

            if (TryGetComponent<TouchControler>(out var control))
            {
                control.enabled = false;
            }

           
            Debug.Log("RAM incrustada correctamente.");
        }
    }
   
}
