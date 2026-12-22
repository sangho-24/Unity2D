using UnityEngine;

public class Enemy : Entity
{
    protected override void Death()
    {
        Debug.Log($"{name} »ç¸Á");
        Destroy(gameObject);
    }
}
