using UnityEngine;
using UnityEngine.InputSystem;

public class Teleport : MonoBehaviour
{
    public InputActionReference action;
    private bool isOutside = false;

    void Start()
    {
        action.action.Enable();
        action.action.performed += (ctx) => {
            if (isOutside) {
                transform.position = new Vector3(0f, 0f, 0f);
            } else {
                transform.position = new Vector3(40f, 40f, 40f);
            }; 

            isOutside = !isOutside;
        };
    }
}