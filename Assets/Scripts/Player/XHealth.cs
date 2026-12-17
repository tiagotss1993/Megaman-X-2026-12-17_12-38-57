
using UnityEngine;

public class XHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 16;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || damage <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log("X recebeu dano! Energia: " +
                  currentHealth + "/" + maxHealth);

        if (IsDead)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("X morreu! Game Over.");
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        Debug.Log("X recuperou energia: " +
                  currentHealth + "/" + maxHealth);
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;

        Debug.Log(
            "Energia restaurada: " +
            currentHealth + "/" + maxHealth
        );
    }


    //private void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.H))
    //    {
    //        TakeDamage(2);
    //    }

    //    if (Input.GetKeyDown(KeyCode.J))
    //    {
    //        Heal(2);
    //    }
    //}
}
