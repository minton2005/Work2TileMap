using UnityEngine;
using TMPro;

public class PlayerHP : MonoBehaviour
{
    public int maxHP = 100;
    private int currentHP;

    public TextMeshProUGUI hpText;

    void Start()
    {
        currentHP = maxHP;
        UpdateHPDisplay();
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        UpdateHPDisplay();

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void UpdateHPDisplay()
    {
        hpText.text = currentHP.ToString();
    }

    private void Die()
    {
        GameManager.instance.GameOver();
        // ปิดการควบคุมหรือแอนิเมชันตายได้ที่นี่
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Spike"))
        {
            TakeDamage(20);
            Debug.Log("โดน spike แล้ว! HP เหลือ: " + currentHP);
        }
    }
}
