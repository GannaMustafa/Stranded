using UnityEngine;

public class PlayerMovement : MonoBehaviour
{  
    
    
    
    public float moveSpeed = 5f; 


    private Rigidbody rb;

    public Transform playerCamera; 

  

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Movement();
    }

    void Movement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (playerCamera == null)
        {
            Debug.LogWarning("Player Camera is not assigned in the Inspector");
            return;
        }

        Vector3 camForward = playerCamera.forward;
        Vector3 camRight = playerCamera.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * vertical + camRight * horizontal).normalized;

        Vector3 targetVelocity = new Vector3(moveDir.x * moveSpeed, rb.linearVelocity.y, moveDir.z * moveSpeed);

        rb.linearVelocity = targetVelocity;
    }
}
