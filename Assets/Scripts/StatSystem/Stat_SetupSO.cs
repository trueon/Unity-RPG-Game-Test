using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Default Stat Setup", fileName = "Default Stat Setup")]
public class Stat_SetupSO : ScriptableObject
{
    [Header("Resources")]
    public float maxHealth = 100;
    public float healthRegen;

    [Header("Offense - Physical")]
    public float attackSpeed = 1;
    public float damage = 10;
    public float critRate;
    public float critDamage = 150;
    public float armorPenetration;

    [Header("Offense - Elemental")]
    public float iceDamage;
    public float fireDamage;
    public float lightningDamage;

    [Header("Defense - Physical")]
    public float armor;
    public float evasion;

    [Header("Defense - Elemental")]
    public float iceResistance;
    public float fireResistance;
    public float lightningResistance;

    [Header("Major")]
    public float strength;
    public float agility;
    public float intelligence;
    public float vitality;
}
