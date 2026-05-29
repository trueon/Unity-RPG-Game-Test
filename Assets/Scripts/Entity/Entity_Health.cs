using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour, IDamageable
{
    private Slider healthBar;
    private Entity_VFX entityVfx;
    private Entity entity;
    private Entity_Stats entityStats;

    [SerializeField] protected float currentHealth;
    [SerializeField] protected bool isDead;

    [Header("Health Regen")]
    [SerializeField] private float regenInterval = 1;
    [SerializeField] private bool canRegenerateHealth = true;

    [Header("On Damage Knockback")]
    [SerializeField] private Vector2 knockbackPower = new Vector2(2.5f, 2.5f);
    [SerializeField] private Vector2 heavyKnockbackPower = new Vector2(7, 7);
    [SerializeField] private float heavyKnockbackDuration = 0.5f;
    [SerializeField] private float knockbackDuration = 0.2f;
    [Header("On Heavy Damage Knockback")]
    [SerializeField] private float heavyDamageThreshhold = 0.3f; // percentage of health you should lose for it to be considered heavy
    
    protected virtual void Awake()
    {
        entityVfx = GetComponent<Entity_VFX>();
        entity = GetComponent<Entity>();
        entityStats = GetComponent<Entity_Stats>();
        healthBar = GetComponentInChildren<Slider>();

        currentHealth = entityStats.GetMaxHealth();
        UpdateHealthBar();

        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }

    // makes the entity take a certain amount of damage after damage calculations
    public virtual bool TakeBaseDamage(float damage, Transform damageDealer, float elementalDamage, ElementType elementType)
    {
        if (isDead)
            return false;

        if (AttackEvaded())
        {
            return false;
        }

        Entity_Stats attackerStats = damageDealer.GetComponent<Entity_Stats>();
        float armorReduction = attackerStats != null ? attackerStats.GetArmorPenetration() : 0;

        float mitigation = entityStats.GetArmorMitigation(armorReduction);
        float physcialDamageTaken = damage * (1 - mitigation);

        float elementalResistance = entityStats.GetElementalResistance(elementType);
        float elementalDamageTaken = elementalDamage * (1 - elementalResistance);

        TakeKnockback(damageDealer, physcialDamageTaken);

        ReduceHp(physcialDamageTaken + elementalDamageTaken);

        return true;
    }

    // determines if the attack is invaded based on random chance
    private bool AttackEvaded() => Random.Range(0, 100) < entityStats.GetEvasion();

    // regenerates the entity's health over time
    private void RegenerateHealth()
    {
        if (!canRegenerateHealth)
            return;

        float regenAmount = entityStats.resources.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }

    // handles healing effects 
    public void IncreaseHealth(float healAmount)
    {
        if (isDead)
            return;

        float newHealth = currentHealth + healAmount;
        float maxHealth = entityStats.GetMaxHealth();

        currentHealth = Mathf.Min(maxHealth, newHealth);
        UpdateHealthBar();
    }

    // reduces the entity's health by a certain amount
    public void ReduceHp(float damage)
    {
        entityVfx?.PlayOnDamageVfx();
        currentHealth -= damage;
        UpdateHealthBar();

        if (currentHealth <= 0)
            Die();
    }

    // kills the entity and plays relevant effects
    private void Die()
    {
        isDead = true;
        entity.EntityDeath();
    }

    // updates the health bar after the entity takes or heals damage
    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth / entityStats.GetMaxHealth();       
        }

    }

    // knocks back the entity when hit
    private void TakeKnockback(Transform damageDealer, float physicalDamageTaken)
    {
        Vector2 knockback = CalculateKnockback(physicalDamageTaken, damageDealer);
        float duration = CalculateDuration(physicalDamageTaken);

        entity?.ReceiveKnockback(knockback, duration);
    }
    
    // calculates how far the entity is knocked back
    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        int direction = transform.position.x > damageDealer.position.x ? 1 : -1;

        Vector2 knockback = IsHeavyDamage(damage) ? heavyKnockbackPower : knockbackPower;
        knockback.x *= direction;

        return knockback;
    }

    // calculates how long an entity is knocked back depending on the attack received
    private float CalculateDuration(float damage) => IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;

    // determines if the attack is considered heavy damage for the sake of knockback effects
    private bool IsHeavyDamage(float damage) => damage / entityStats.GetMaxHealth() >= heavyDamageThreshhold;
}
