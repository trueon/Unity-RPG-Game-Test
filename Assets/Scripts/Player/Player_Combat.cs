using UnityEngine;

public class Player_Combat : Entity_Combat
{
    [Header("Counter Attack Details")]
    [SerializeField] private float counterRecovery;

    public bool CounterAttackPerformed()
    {
        bool hasCountered = false;

        foreach (var target in GetDetectedColliders())
        {
            ICounterable counterable = target.GetComponent<ICounterable>();

            if (counterable == null)
                continue;

            if (counterable.CanBeCountered)
            {
                counterable.HandleCounter();
                hasCountered = true;
            }
        }

        return hasCountered;
    }

    public float GetCounterRecoveryDuration() => counterRecovery;
}
