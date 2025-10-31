using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;         
    public int maxBounces = 3;         
    private int bounceCount = 0;       
    private Rigidbody2D rb;           

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearVelocity = transform.right * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerHit playerHit = collision.gameObject.GetComponent<PlayerHit>();

        if (playerHit != null)
        {
            playerHit.FlashRed(0.5f);

            if (collision.gameObject.CompareTag("Player"))
            {
                ScoreController.Instance.AddScoreToPlayer2(20);
                collision.gameObject.transform.position = new Vector3(-8, 0, 0);
            }
            else if (collision.gameObject.CompareTag("Player2"))
            {
                ScoreController.Instance.AddScoreToPlayer1(20);
                collision.gameObject.transform.position = new Vector3(8, 0, 0);
            }

            
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
           
            bounceCount++;
            if (bounceCount > maxBounces)
                Destroy(gameObject);
        }
    }
}
