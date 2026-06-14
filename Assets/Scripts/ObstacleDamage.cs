using UnityEngine;
using System.Collections;
public class ObstacleDamage : MonoBehaviour
{
    public float knockbackX = -6f;
    public float knockbackY = 4f;
    public float knockbackDuration = 0.25f;
    public float damageCooldown = 0.7f;
    private bool canDamage = true;
    void OnTriggerEnter2D(Collider2D other)
    {
        HitPlayer(other.gameObject);
    }
    void OnTriggerStay2D(Collider2D other)
    {
        HitPlayer(other.gameObject);
    }
    void HitPlayer(GameObject target)
    {
        if (!canDamage) return;
        if (!target.CompareTag("Player")) return;
        canDamage = false;
        AudioManager.Instance.PlayObstacleSFX(); // 👈 추가
        GameManager.Instance.TakeDamage();
        HanGyodonMove move = target.GetComponent<HanGyodonMove>();
        if (move != null)
        {
            move.Knockback(
                knockbackX,
                knockbackY,
                knockbackDuration
            );
        }
        Debug.Log("장애물 충돌 성공");
        StartCoroutine(CooldownRoutine());
    }
    IEnumerator CooldownRoutine()
    {
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}