using UnityEngine;
using UnityEngine.InputSystem;

public class Jumpin : MonoBehaviour
{

     [Header("Jumpin")]
    public float jumpSpeed = 5f;
    public float gravity = - 10f;
    
    float groundY=0;
    float horizontalMovement;
    float verticalSpeed;
    bool isGrounded = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        handleJump();
    }


        public void handleJump()
    {
              if (!isGrounded)
        {
            verticalSpeed += gravity * Time.deltaTime;
            Vector2 pos = transform.localPosition;
            pos.y += verticalSpeed * Time.deltaTime;
            transform.localPosition = pos;
            Debug.Log("Jumpin");
        }

        if (transform.localPosition.y <= groundY)
        {
            transform.localPosition = new Vector2(transform.localPosition.x, groundY);
            verticalSpeed=0;
            isGrounded = true;
        }

    }

        public void Jump (InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            
            verticalSpeed = jumpSpeed;
            isGrounded = false;
        }
    }
}
