using UnityEngine;

public class ZombieController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;  

    private Vector2 moveInput;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
       
        moveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    }

    private void FixedUpdate()
    {
       
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);

     
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}
