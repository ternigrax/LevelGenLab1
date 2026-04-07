using UnityEngine;
using UnityEngine.SceneManagement;

public class SimplePlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;
    public LayerMask groundMask;

    private Rigidbody rb;
    private bool isGrounded;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(horizontal, 0f, vertical).normalized;
        rb.velocity = new Vector3(move.x * speed, rb.velocity.y, move.z * speed);

        // Проверка земли
        isGrounded = Physics.CheckSphere(transform.position - Vector3.up * 0.5f, 0.3f, groundMask);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // Если игрок упал ниже -5 по оси Y, перезапускаем текущую сцену
        if (transform.position.y < -5f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}