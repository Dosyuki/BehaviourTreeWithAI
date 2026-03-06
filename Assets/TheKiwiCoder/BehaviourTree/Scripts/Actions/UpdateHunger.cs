using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class UpdateHunger : ActionNode
{
    public float hungerDepletionRate = 5f;

    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        blackboard.hunger -= hungerDepletionRate * Time.deltaTime;
        
        // Clamp hunger strictly to non-negative
        if (blackboard.hunger < 0) {
            blackboard.hunger = 0f;
        }

        return State.Running;
    }
}
