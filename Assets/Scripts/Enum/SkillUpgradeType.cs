using UnityEngine;

public enum SkillUpgradeType
{
    None,
    // ----- Dash Tree -----
    Dash,
    Dash_CloneOnStart, // Create a clone when dash starts
    Dash_CloneOnStartAndArrival, // Create a clone when dash starts and ends
    Dash_ShardOnStart, // Create a shard when dash starts
    Dash_ShardOnStartAndArrival, // Create a shard when dash starts and ends

    // ----- Shard Tree -----
    Shard, // Shard explodes when touched by an enemy or when time runs out
    Shard_MoveToEnemy, // Shard will move to the nearest enemy
    Shard_MultiCast, // Shard ability can have up to N charges, 0 cooldown
    Shard_Teleport, // You can swap places with the last Shard created
    Shard_TeleportAndHeal // When you swap places with your Shard, you heal back to the HP you had when you created the shard
}
