using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class Entity_VFX : MonoBehaviour
{
    private SpriteRenderer sr;
    private Entity entity;

    [Header("On Taking Damage VFX")]
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageVfxDuration = 0.2f;
    private Material originalMaterial;
    private Coroutine onDamageVfxCoroutine;

    [Header("On Doing Damage VFX")]
    [SerializeField] private Color hitVfxColor = Color.white;
    [SerializeField] private GameObject hitVfx;
    [SerializeField] private GameObject critHitVfx;

    [Header("Element Colors")]
    [SerializeField] private Color chillVfx = Color.cyan;
    [SerializeField] private Color burnVfx = Color.red;
    [SerializeField] private Color electrifyVfx = Color.yellow;
    private Color originalHitVfxColor;
    private Coroutine statusVfxCo;

    private void Awake()
    {
        entity = GetComponent<Entity>();   
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
        originalHitVfxColor = hitVfxColor;
    }

    // handles visual effects based on the player's elemental damage type
    public void PlayOnStatusVfx(float duration, ElementType elementType)
    {
        if (statusVfxCo != null)
            StopCoroutine(statusVfxCo);

        if (elementType == ElementType.Ice)
            statusVfxCo = StartCoroutine(PlayStatusVfxCo(duration, chillVfx));

        if (elementType == ElementType.Fire)
            statusVfxCo = StartCoroutine(PlayStatusVfxCo(duration, burnVfx));

        if (elementType == ElementType.Lightning)
            statusVfxCo = StartCoroutine(PlayStatusVfxCo(duration, electrifyVfx));
    }

    // disables the vfx when called
    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }

    // plays the coroutine that dictates how long the visual effect lasts
    private IEnumerator PlayStatusVfxCo(float duration, Color effectColor)
    {
        float tickInterval = 0.25f;
        float timer = 0;

        Color lightColor = effectColor * 1.2f;
        Color darkColor = effectColor * 0.8f;

        bool toggle = false;

        while (timer < duration)
        {
            sr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;

            yield return new WaitForSeconds(tickInterval);
            timer += tickInterval;
        }

        sr.color = Color.white;
    }

    // creates an on-hit visual effect that differs based on whether or not the attack was a crit
    public void CreateOnHitVFX(Transform target, bool isCrit)
    {
        GameObject hitPrefab = isCrit ? critHitVfx : hitVfx;
        GameObject vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);

        if (!isCrit)
            vfx.GetComponentInChildren<SpriteRenderer>().color = hitVfxColor;

        if (entity.facingDirection == -1 && isCrit)
            vfx.transform.Rotate(0, 180, 0);
    }

    // changes the on-hit effect to blue if the enemy is chilled
    public void UpdateOnHitColor(ElementType elementType)
    {
        if (elementType == ElementType.Ice)
            hitVfxColor = chillVfx;

        if (elementType == ElementType.None)
            hitVfxColor = originalHitVfxColor;
    }

    // makes the enemy highlighted red when hit to show impact
    public void PlayOnDamageVfx()
    {
        if (onDamageVfxCoroutine != null)
            StopCoroutine(onDamageVfxCoroutine);

        onDamageVfxCoroutine = StartCoroutine(OnDamageVfxCo());
    }

    // coroutine that dictates how long the onDamageVfx lasts
    private IEnumerator OnDamageVfxCo()
    {
        sr.material = onDamageMaterial;
        yield return new WaitForSeconds(onDamageVfxDuration);
        sr.material = originalMaterial;
    }
}
