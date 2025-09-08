using UnityEngine;

public class Stok : MonoBehaviour
{

    [Header("Lugar exacto donde se incrusta")]
    public Transform puntoIncrustacion;

    [System.Obsolete]
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RAM"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            TouchControler controller = FindFirstObjectByType<TouchControler>();

            if (rb != null)
            {
                // Quitar la física para que no se mueva más
                rb.isKinematic = true;
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            // Posicionar y rotar en el punto exacto
            other.transform.position = puntoIncrustacion.position;
            other.transform.rotation = puntoIncrustacion.rotation;

            // Desactivar el script de movimiento para que no lo siga moviendo
            if (controller != null)
            {
                controller.enabled = false;
            }
        }
    }
}
