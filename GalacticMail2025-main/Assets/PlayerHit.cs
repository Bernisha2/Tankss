using UnityEngine;

public class PlayerHit : MonoBehaviour
{
    public AudioManager audioManager;
    private SpriteRenderer sr;
    private Color originalColor;
    private float redTimer = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    void Update()
    {
        if (redTimer > 0)
        {
            redTimer -= Time.deltaTime;
            if (redTimer <= 0)
            {
                sr.color = originalColor;
            }
        }
    }

    public void FlashRed(float duration)
    {
        sr.color = Color.red;
        redTimer = duration;
        if (audioManager != null){
            audioManager.PlaySFX(audioManager.grunt);
        }
    }
}
