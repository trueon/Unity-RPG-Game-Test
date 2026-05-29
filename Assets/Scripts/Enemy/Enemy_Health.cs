 using UnityEngine;

public class Enemy_Health : Entity_Health
{
    private Enemy enemy => GetComponent<Enemy>();

    public override bool TakeBaseDamage(float damage, Transform damageDealer, float elementalDamage, ElementType elementType)
    {
        bool wasHit = base.TakeBaseDamage(damage, damageDealer, elementalDamage, elementType);

        if (!wasHit)
            return false;

        if (damageDealer.CompareTag("Player"))
            enemy.TryEnterBattleState(damageDealer);

        return true;
    }

}
