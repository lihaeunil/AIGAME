using UnityEngine;
using System.Collections;
public class HanGyodonMove : MonoBehaviour
{
    public float baseSpeed = 5f;
    public float boostSpeed = 10f;
    public float jumpPower = 10f;
    public int maxJumpCount = 2;
    public float gameOverY = -6f;
    private int jumpCount = 0;
    private Rigidbody2D rb;
    private bool isKnockback = false;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
    void Update()
    {
        if (!GameManager.Instance.IsGameRunning)
            return;
        if (transform.position.y < gameOverY)
        {
            AudioManager.Instance.PlayDeathSFX();
            GameManager.Instance.GameOver();
            return;
        }
        if (isKnockback)
            return;
        float currentSpeed = (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            ? boostSpeed
            : baseSpeed;
        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumpCount)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            jumpCount++;
            AudioManager.Instance.PlayJumpSFX();
        }
    }
    public void SetSpeed(float newBaseSpeed, float newBoostSpeed) // 👈 추가
    {
        baseSpeed = newBaseSpeed;
        boostSpeed = newBoostSpeed;
    }
    public void Knockback(float xForce, float yForce, float duration)
    {
        StartCoroutine(KnockbackRoutine(xForce, yForce, duration));
    }
    private IEnumerator KnockbackRoutine(float xForce, float yForce, float duration)
    {
        isKnockback = true;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(xForce, yForce), ForceMode2D.Impulse);
        yield return new WaitForSeconds(duration);
        isKnockback = false;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            jumpCount = 0;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "DeathZone")
        {
            AudioManager.Instance.PlayDeathSFX();
            GameManager.Instance.GameOver();
        }
    }
}