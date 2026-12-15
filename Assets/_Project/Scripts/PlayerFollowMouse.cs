using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFollowMouse : MonoBehaviour
{
    private Camera mainCam;
    private float angle;
    private Vector2 _lastDirection = Vector2.down;
    public Vector2 lastDirection => _lastDirection;

    private void Awake()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }

    // Mouse position is used for sprite/attack direction, while 
    // WASD is used for movement
    public void OnLook(InputAction.CallbackContext context)
    {
        Vector2 mousePos = mainCam.ScreenToWorldPoint(context.ReadValue<Vector2>());
        _lastDirection = (mousePos - ((Vector2)transform.position)).normalized;
    }
}