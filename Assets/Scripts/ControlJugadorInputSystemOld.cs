using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class ControlJugadorInputSystemOld : MonoBehaviour
{
    public InputAction moveAction;
    public float velocity;

    private Rigidbody2D fisica;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction.Enable();
    }

    // Update is called once per frame
     void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();

        Vector2 position = (Vector2)transform.position + move*velocity*Time.deltaTime;

        transform.position = position;
    }
}
