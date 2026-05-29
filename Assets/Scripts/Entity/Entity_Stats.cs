using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat_SetupSO defaultStatSetup;

    public ElementType elementType;
    public Stat_ResourceGroup resources;
    public Stat_OffenseGroup offense;
    public Stat_DefenseGroup defense;
    public Stat_MajorGroup major;


    // determines which kind of element is used for the attack and how much damage it deals for calculations
    public float GetElementalDamage(out ElementType element, float scaleFactor = 1)
    {
        float fireDamage = offense.fireDamage.GetValue();
        float iceDamage = offense.iceDamage.GetValue();
        float lightningDamage = offense.lightningDamage.GetValue();
        float bonusElementalDamage = major.intelligence.GetValue();

        float highestDamageType = fireDamage;
        element = ElementType.Fire;

        if (iceDamage > highestDamageType)
        {
            highestDamageType = iceDamage;
            element = ElementType.Ice;
        }
        if (lightningDamage > highestDamageType)
        {
            highestDamageType = lightningDamage;
            element = ElementType.Lightning;
        }
        if (highestDamageType <= 0)
        {
            element = ElementType.None;
            return 0;
        }

        float bonusFire = (element == ElementType.Fire) ? 0 : fireDamage * 0.5f;
        float bonusIce = (element == ElementType.Ice) ? 0 : iceDamage * 0.5f;
        float bonusLightning = (element == ElementType.Lightning) ? 0 : lightningDamage * 0.5f;

        float weakerElementsDamage = bonusFire + bonusIce + bonusLightning;

        float finalDamage = highestDamageType + bonusElementalDamage + weakerElementsDamage;

        return finalDamage * scaleFactor;
    }

    // gets the elemental resistance for the entity for damage calculations
    public float GetElementalResistance(ElementType elementType)
    {
        float baseResistance = 0;
        float bonusResistance = major.intelligence.GetValue() * 0.5f;

        switch (elementType)
        {
            case ElementType.Fire:
                baseResistance = defense.fireResistance.GetValue(); break;

            case ElementType.Ice:
                baseResistance = defense.iceResistance.GetValue(); break;

            case ElementType.Lightning:
                baseResistance = defense.lightningResistance.GetValue(); break;
        }

        float resistance = (baseResistance + bonusResistance) / 100;
        float resistanceCap = 0.75f;

        return Mathf.Clamp(resistance, 0, resistanceCap);
    }

    // gets the physical damage dealt to be used for damage calculations
    public float GetPhysicalDamage(out bool isCrit, float scaleFactor = 1)
    {
        float baseDamage = offense.damage.GetValue();
        float bonusDamage = major.strength.GetValue();
        float totalBaseDamage = baseDamage + bonusDamage;

        float baseCritRate = offense.critRate.GetValue();
        float bonusCritRate = major.agility.GetValue() * 0.3f;
        float critRate = baseCritRate + bonusCritRate;

        float baseCritDamage = offense.critDamage.GetValue();
        float bonusCritDamage = major.strength.GetValue() * 0.5f;
        float critDamage = (baseCritDamage + bonusCritDamage) / 100;

        isCrit = Random.Range(0, 100) < critRate;
        float finalDamage = isCrit ? totalBaseDamage * critDamage : totalBaseDamage;

        return finalDamage;
    }

    // takes armor penetration stat into account for damage calculations
    public float GetArmorPenetration()
    {
        float finalReduction = offense.armorPenetration.GetValue() / 100;
        return finalReduction;
    }

    // gets the armor mitigation for damage calculations
    public float GetArmorMitigation(float armorReduction)
    {
        float baseArmor = defense.armor.GetValue();
        float bonusArmor = major.vitality.GetValue(); // + 1 per point
        float totalArmor = baseArmor + bonusArmor;

        float reductionMultiplier = Mathf.Clamp(1 - armorReduction, 0, 1);

        float mitigation = totalArmor / (totalArmor + 100);
        float mitigationCap = 0.85f;

        return Mathf.Clamp(mitigation, 0, mitigationCap) * reductionMultiplier;
    }

    // gets the max health
    public float GetMaxHealth()
    {
        float baseHealth = resources.maxHealth.GetValue();
        float bonusHealth = major.vitality.GetValue() * 5;
        float finalMaxHealth = baseHealth + bonusHealth;

        return finalMaxHealth;
    }


    // gets the evasion, which determines if an attack is dodged
    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * 0.5f;

        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 85;

        return Mathf.Clamp(totalEvasion, 0, evasionCap);
    }

    // organized stats for ease of use
    public Stat GetStatByType(StatType type)
    {
        switch (type)
        {
            // resource stats
            case StatType.MaxHealth: return resources.maxHealth;
            case StatType.HealthRegen: return resources.healthRegen;

            // major stats
            case StatType.Strength: return major.strength;
            case StatType.Agility: return major.agility;
            case StatType.Intelligence: return major.intelligence;
            case StatType.Vitality: return major.vitality;

            // offense stats
            case StatType.AttackSpeed: return offense.attackSpeed;
            case StatType.CritRate: return offense.critRate;
            case StatType.CritDamage: return offense.critDamage;
            case StatType.ArmorPenetration: return offense.armorPenetration;
            case StatType.Damage: return offense.damage;

            case StatType.IceDamage: return offense.iceDamage;
            case StatType.FireDamage: return offense.fireDamage;
            case StatType.LightningDamage: return offense.lightningDamage;

            // defense stats
            case StatType.Armor: return defense.armor;
            case StatType.Evasion: return defense.evasion;

            case StatType.IceResistance: return defense.iceResistance;
            case StatType.FireResistance: return defense.fireResistance;
            case StatType.LightningResistance: return defense.lightningResistance;

            default:
                Debug.LogWarning($"StatType {type} not implemented yet.");
                return null;

        }
    }

    // organizes stat spread to be used in the inspector 

    [ContextMenu("Update Default Stat Setup")]
    public void ApplyDefaultStatSetup()
    {
        if (defaultStatSetup == null)
        {
            Debug.Log("No default stat setup");
            return;
        }

        resources.maxHealth.SetBaseValue(defaultStatSetup.maxHealth);
        resources.healthRegen.SetBaseValue(defaultStatSetup.healthRegen);

        offense.attackSpeed.SetBaseValue(defaultStatSetup.attackSpeed);
        offense.damage.SetBaseValue(defaultStatSetup.damage);
        offense.critRate.SetBaseValue(defaultStatSetup.critRate);
        offense.critDamage.SetBaseValue(defaultStatSetup.critDamage);
        offense.armorPenetration.SetBaseValue(defaultStatSetup.armorPenetration);

        offense.iceDamage.SetBaseValue(defaultStatSetup.iceDamage);
        offense.fireDamage.SetBaseValue(defaultStatSetup.fireDamage);
        offense.lightningDamage.SetBaseValue(defaultStatSetup.lightningDamage);

        defense.armor.SetBaseValue(defaultStatSetup.armor);
        defense.evasion.SetBaseValue(defaultStatSetup.evasion);

        defense.iceResistance.SetBaseValue(defaultStatSetup.iceResistance);
        defense.fireResistance.SetBaseValue(defaultStatSetup.fireResistance);
        defense.lightningResistance.SetBaseValue(defaultStatSetup.lightningResistance);

        major.strength.SetBaseValue(defaultStatSetup.strength);
        major.agility.SetBaseValue(defaultStatSetup.agility);
        major.intelligence.SetBaseValue(defaultStatSetup.intelligence);
        major.vitality.SetBaseValue(defaultStatSetup.vitality);
    }
}
