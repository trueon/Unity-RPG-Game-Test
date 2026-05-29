using UnityEngine;

public class Object_Chest : MonoBehaviour, IDamageable
{
    private Animator anim => GetComponentInChildren<Animator>();

    private Rigidbody2D rb => GetComponent<Rigidbody2D>();

    private Entity_VFX fx => GetComponent<Entity_VFX>();

    [Header("Open Details")]
    [SerializeField] private Vector2 chestKnockback;

    // makes the chest get knocked back a little and then open when hit
    public bool TakeBaseDamage(float damage, Transform damageDealer, float elementalDamage = 0, ElementType elementType = ElementType.None)
    {
        fx.PlayOnDamageVfx();
        anim.SetBool("chestOpen", true);

        rb.linearVelocity = chestKnockback;
        rb.angularVelocity = Random.Range(-100f, 100f);

        return true;
    }
}
