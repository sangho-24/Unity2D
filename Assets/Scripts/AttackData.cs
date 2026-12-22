using UnityEngine;

[System.Serializable]
public class AttackData
{
    public Vector2 attackOffset;

    [Min(0f)]
    public float attackRadius = 1f;

    public int attackDamage = 10;

    [Header("Attack Range Cut")]
    [Range(0f, 0.5f)] public float topCutRatio;
    [Range(0f, 0.5f)] public float bottomCutRatio;
    [Range(0f, 0.5f)] public float leftCutRatio;
    [Range(0f, 0.5f)] public float rightCutRatio;
}