using UnityEngine;
using UnityEngine.Rendering;

public class Entity_Combat : MonoBehaviour
{
    private Entity_VFX vfx;
    private Entity_Stats stats;
   
    [Header("Target Detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 1;
    [SerializeField] private LayerMask whatIsTarget;

    [Header("Status Effect Details")]
    [SerializeField] private float defaultDuration = 3;
    [SerializeField] private float slowMultiplier = 0.2f;
    [SerializeField] private float electrifyChargeBuildup = 0.4f;
    [Space]
    [SerializeField] private float fireScale = 0.8f;
    [SerializeField] private float lightningScale = 2.5f;

    private void Awake()
    {
        vfx = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
    }

    // gets all stats, resulting damage, target, and applies damage depending on them
    public void PerformAttack()
    {

        foreach (var target in GetDetectedColliders())
        {
            IDamageable damageable = target.GetComponent<IDamageable>();

            if (damageable == null)
                continue;

            float damage = stats.GetPhysicalDamage(out bool isCrit, 1.5f);
            float elementalDamage = stats.GetElementalDamage(out ElementType elementType, 0.6f);
            bool targetGotHit = damageable.TakeBaseDamage(damage, transform, elementalDamage, elementType);

            if (elementType != ElementType.None)
                ApplyStatusEffect(target.transform, elementType, 1.2f);

            if (targetGotHit)
            {
                vfx.UpdateOnHitColor(elementType);
                vfx.CreateOnHitVFX(target.transform, isCrit);
            }
        }
    }

    // applies status effects on the target
    public void ApplyStatusEffect(Transform target, ElementType elementType, float scaleFactor = 1)
    {
        Entity_StatusHandler statusHandler = target.GetComponent<Entity_StatusHandler>();

        if (statusHandler == null)
            return;

        if (elementType == ElementType.Ice && statusHandler.CanBeApplied(ElementType.Ice))
            statusHandler.ApplyChillEffect(defaultDuration, slowMultiplier);

        if (elementType == ElementType.Fire && statusHandler.CanBeApplied(ElementType.Fire))
        {
            scaleFactor = fireScale;
            float fireDamage = stats.offense.fireDamage.GetValue() * scaleFactor;
            statusHandler.ApplyBurnEffect(defaultDuration, fireDamage);
        }

        if (elementType == ElementType.Lightning && statusHandler.CanBeApplied(ElementType.Lightning))
        {
            scaleFactor = lightningScale;
            float lightningDamage = stats.offense.lightningDamage.GetValue() * scaleFactor;
            statusHandler.ApplyElectrifyEffect(defaultDuration, lightningDamage, electrifyChargeBuildup);
        }

    }

    // checks any colliders in the attack radius
    protected Collider2D[] GetDetectedColliders()
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget);
    }

    // quality of life visual for raycast debugging
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }
}
