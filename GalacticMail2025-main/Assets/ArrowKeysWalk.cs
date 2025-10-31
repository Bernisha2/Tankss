using UnityEngine;

public class ArrowKeysWalk : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 90f;
    public float fireRate = 0.2f;
    public GameObject bulletPrefab;
    public Transform gunPoint;
    public Animator animator;

    private Rigidbody2D rb;
    private float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 0;
    }

    void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    void HandleMovement()
    {
        if (Input.GetKey(KeyCode.UpArrow))
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        else if (Input.GetKey(KeyCode.DownArrow))
            transform.Translate(-Vector3.right * moveSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.LeftArrow))
            transform.Rotate(0, 0, turnSpeed * Time.deltaTime);
        else if (Input.GetKey(KeyCode.RightArrow))
            transform.Rotate(0, 0, -turnSpeed * Time.deltaTime);
    }

    void HandleShooting()
    {
        if (Input.GetKey(KeyCode.RightShift) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate; 
            animator.SetTrigger("Shoot");
            GetComponent<AudioSource>().Play();
            Instantiate(bulletPrefab, gunPoint.position, gunPoint.rotation);
        }
    }
}
