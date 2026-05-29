using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [Header("Counter Attack Window")]
    [SerializeField] private GameObject attackAlert;
  
    // shows an exclamation mark above the enemy's head for easy countering if enabled
    public void EnableAttackAlert(bool enable) => attackAlert.SetActive(enable);
}
