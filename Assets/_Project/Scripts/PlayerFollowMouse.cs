using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFollowMouse : MonoBehaviour
{
    [SerializeField]
    private Camera mainCam;
    private float angle;
    private Vector2 _lastDirection = Vector2.down;
    public Vector2 lastDirection => _lastDirection;

    private void Awake()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }

    // Using the mouse position get the angle the player needs to turn to,
    // rather than the direction the player is moving using WASD
    public void OnLook(InputAction.CallbackContext context)
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(context.ReadValue<Vector2>());
        Vector2 direction = (mousePos - transform.position);
        _lastDirection = direction.normalized; // Used for attacks
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    // Player turns towards the mouse so they can attack in that direction
    private void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}