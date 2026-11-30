using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    public float moveForce = 10f;

    public Transform orientation;

    private Rigidbody rb;
    private Vector3 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        
        moveInput = Vector3.ClampMagnitude(new Vector3(moveX, 0f, moveZ), 1f);
    }

    void FixedUpdate()
    {
        Vector3 moveDirection = orientation.forward * moveInput.z + orientation.right * moveInput.x;

        moveDirection.y = 0f;
        moveDirection.Normalize();

        rb.AddForce(moveDirection * moveForce, ForceMode.Force);
    }
}