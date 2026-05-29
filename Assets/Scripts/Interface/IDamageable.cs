using UnityEngine;

public interface IDamageable
{
    public bool TakeBaseDamage(float damage, Transform damageDealer, float elementalDamage, ElementType elementType);
}
