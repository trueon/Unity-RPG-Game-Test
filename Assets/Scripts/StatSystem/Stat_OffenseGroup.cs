using System;
using UnityEngine;

[Serializable]
public class Stat_OffenseGroup
{
    public Stat attackSpeed;

    // Physical Damage
    public Stat damage;
    public Stat critDamage;
    public Stat critRate;
    public Stat armorPenetration;

    // Elemental Damage
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightningDamage;
}
