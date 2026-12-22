using UnityEngine;

public class Enemy : Entity
{
    public void TakeDamage(int damage)
    {
        if (TryApplyDamage(damage) && currentHP <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        Debug.Log($"{name} »ç¸Á");
        Destroy(gameObject);
    }
}
