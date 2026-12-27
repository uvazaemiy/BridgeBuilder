using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float health;

    private void Start()
    {
        EventBus.OnHealthChange(health);
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        
        EventBus.OnHealthChange(health);

        if (health <= 0)
        {
            health = 0;
            Destroy(gameObject);
        }
    }
}
