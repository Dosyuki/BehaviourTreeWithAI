using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class FindFood : ActionNode
{
    public float hungerThreshold = 50f;
    public string foodNameTag = "Food";

    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (blackboard.hunger > hungerThreshold) {
            return State.Failure; // Not hungry enough yet
        }

        // If we already have a food target and it hasn't been destroyed, go towards it
        if (blackboard.foodTarget != null) {
            blackboard.moveToPosition = blackboard.foodTarget.transform.position;
            return State.Success;
        }

        // Find closest food
        GameObject[] foods = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        GameObject closestFood = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject go in foods) {
            if (go.name.IndexOf(foodNameTag, System.StringComparison.OrdinalIgnoreCase) >= 0 && go.activeInHierarchy) {
                float dist = Vector3.Distance(context.transform.position, go.transform.position);
                if (dist < closestDistance) {
                    closestDistance = dist;
                    closestFood = go;
                }
            }
            Debug.Log(go.name);
        }

        if (closestFood != null) {
            blackboard.foodTarget = closestFood;
            blackboard.moveToPosition = closestFood.transform.position;
            return State.Success;
        }

        return State.Failure; // Hungry, but no food found. Return failure so it continues roaming.
    }
}
