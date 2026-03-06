using UnityEditor;
using UnityEngine;
using TheKiwiCoder;

public class SetupBasicRoamingV2 : Editor
{
    [MenuItem("Tools/Setup Basic Roaming V2")]
    public static void SetupScene()
    {
        // 1. Duplicate Agent
        GameObject agent = GameObject.Find("Agent");
        if (agent != null) {
            GameObject backupAgent = Instantiate(agent);
            backupAgent.name = "Agent(Backup)";
            backupAgent.SetActive(false); // keep it hidden
            Debug.Log("Created backup agent.");
        } else {
            Debug.LogWarning("Agent GameObject not found in the scene.");
        }

        // 2. Create food spheres
        for (int i = 0; i < 5; i++) {
            GameObject food = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            food.name = "Food";
            
            // Random position near origin
            Vector2 randomCircle = Random.insideUnitCircle * 10f;
            food.transform.position = new Vector3(randomCircle.x, 0.5f, randomCircle.y);

            // Make it green
            Renderer renderer = food.GetComponent<Renderer>();
            Material greenMat = new Material(Shader.Find("Standard"));
            greenMat.color = Color.green;
            renderer.material = greenMat;
            
            // Remove collider if you don't want navmesh agent bumping it physically
            DestroyImmediate(food.GetComponent<Collider>());
        }
        Debug.Log("Created 5 food items.");

        // 3. Duplicate and configure the Behavior Tree
        string originalPath = "Assets/TheKiwiCoder/BehaviourTree/Example/BasicRoaming.asset";
        string newPath = "Assets/TheKiwiCoder/BehaviourTree/Example/BasicRoamingV2.asset";

        AssetDatabase.CopyAsset(originalPath, newPath);
        BehaviourTree newTree = AssetDatabase.LoadAssetAtPath<BehaviourTree>(newPath);

        if (newTree == null) {
            Debug.LogError("Failed to copy or load the new Behavior Tree.");
            return;
        }

        // To make V2, we need:
        // A Parallel node at the root.
        // Child 0: UpdateHunger
        // Child 1: A Selector
        //      Selector Child 0: Sequencer (Eat Logic => FindFood -> EatFood)
        //      Selector Child 1: The Original BasicRoaming RootNode child (which is the actual basic roaming Logic: Repeat -> Sequencer -> RandomPos/MoveTo/Wait)
        
        // Grab the old logic core (the Repeat node attached to the root)
        RootNode root = newTree.rootNode as RootNode;
        Node oldLogic = root?.child;
        if (oldLogic != null) newTree.RemoveChild(newTree.rootNode, oldLogic); // Detach it

        // Build new structure
        var parallel = newTree.CreateNode(typeof(Parallel)) as Parallel;
        var updateHunger = newTree.CreateNode(typeof(UpdateHunger)) as UpdateHunger;
        
        var mainRepeat = newTree.CreateNode(typeof(Repeat)) as Repeat;
        var mainSelector = newTree.CreateNode(typeof(InterruptSelector)) as InterruptSelector;
        
        var eatSequence = newTree.CreateNode(typeof(Sequencer)) as Sequencer;
        var findFood = newTree.CreateNode(typeof(FindFood)) as FindFood;
        var eatFoodNode = newTree.CreateNode(typeof(EatFood)) as EatFood;
        // The Eat Sequence must actually move to the position first
        var moveToFood = newTree.CreateNode(typeof(MoveToPosition)) as MoveToPosition;

        // Position nodes nicely in the editor
        parallel.position = new Vector2(0, 50);
        updateHunger.position = new Vector2(-150, 200);
        mainRepeat.position = new Vector2(150, 200);
        mainSelector.position = new Vector2(150, 300);
        
        eatSequence.position = new Vector2(0, 450);
        oldLogic.position = new Vector2(300, 450);
        
        findFood.position = new Vector2(-150, 600);
        moveToFood.position = new Vector2(0, 600);
        eatFoodNode.position = new Vector2(150, 600);

        // Connect everything using AddChild wrapper methods on BehaviourTree
        newTree.AddChild(newTree.rootNode, parallel);
        
        newTree.AddChild(parallel, updateHunger);
        newTree.AddChild(parallel, mainRepeat);

        newTree.AddChild(mainRepeat, mainSelector);

        newTree.AddChild(mainSelector, eatSequence); // Try to eat first...
        newTree.AddChild(mainSelector, oldLogic);    // ...if not hungry / failed to find food, just roam

        newTree.AddChild(eatSequence, findFood);
        newTree.AddChild(eatSequence, moveToFood);
        newTree.AddChild(eatSequence, eatFoodNode);

        // Ensure variables are properly set
        findFood.hungerThreshold = 50f;
        updateHunger.hungerDepletionRate = 5f;

        EditorUtility.SetDirty(newTree);
        AssetDatabase.SaveAssets();

        // 4. Assign new BT to the main Agent
        if (agent != null) {
            BehaviourTreeRunner runner = agent.GetComponent<BehaviourTreeRunner>();
            if (runner != null) {
                runner.tree = newTree;
                EditorUtility.SetDirty(runner);
                Debug.Log("Successfully assigned BasicRoamingV2 to the Agent.");
            }
        }
    }
}
