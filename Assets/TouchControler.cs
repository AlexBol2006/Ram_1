using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class TouchControler : MonoBehaviour
{
    float distancia = 0;
    float uDistancia = 0;
    [SerializeField] float valor = 0;
    [SerializeField] GameObject RAM;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        var touches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;

        if (touches.Count >= 1)
        {
            TouchStates(touches[0]);
            ObjectMove(touches[0]);
        }

        if (touches.Count >= 2)
        {
            Zoom(touches[0], touches[1]);
        }
    }

    void TouchStates(UnityEngine.InputSystem.EnhancedTouch.Touch toque1)
    {
        if (toque1.phase == UnityEngine.InputSystem.TouchPhase.Began)
        {
            Ray rayo = Camera.main.ScreenPointToRay(toque1.screenPosition);
            if (Physics.Raycast(rayo, out RaycastHit hit))
            {
                Debug.Log("Objeto tocado: " + hit.transform.name);
            }
        }
    }

    void Zoom(UnityEngine.InputSystem.EnhancedTouch.Touch toque1, UnityEngine.InputSystem.EnhancedTouch.Touch toque2)
    {
        distancia = Vector2.Distance(toque1.screenPosition, toque2.screenPosition);

        if (distancia > uDistancia)
        {
            RAM.transform.localScale += Vector3.one * valor;
        }
        else if (distancia < uDistancia)
        {
            RAM.transform.localScale -= Vector3.one * valor;
        }

        uDistancia = distancia;
    }

    void ObjectMove(UnityEngine.InputSystem.EnhancedTouch.Touch punto)
    {
        Ray rayo = Camera.main.ScreenPointToRay(punto.screenPosition);
        RAM.transform.position = rayo.origin + (rayo.direction * 5);
    }
}
