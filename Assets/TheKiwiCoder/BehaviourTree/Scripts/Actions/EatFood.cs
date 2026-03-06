using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class EatFood : ActionNode
{
    public float eatDistance = 1.0f;

    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (blackboard.foodTarget == null) {
            return State.Failure; // Nothing to eat
        }

        float distance = Vector3.Distance(context.transform.position, blackboard.foodTarget.transform.position);

        if (distance <= eatDistance) {
            // Reached food
            Object.Destroy(blackboard.foodTarget);
            blackboard.foodTarget = null;
            blackboard.hunger = 100f; // Restore hunger
            Debug.Log("Nom Nom");
            return State.Success;
        }

        // We are moving towards the food still
        return State.Running;
    }
}
