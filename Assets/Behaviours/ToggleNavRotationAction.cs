using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ToggleNavRotation", story: "Toggles [Self] navMeshAgent UpdateRotation to [Boolean]", category: "Action", id: "cf0db437c03becc442de7f7bc998dee6")]
public partial class ToggleNavRotationAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> Boolean;

    private NavMeshAgent selfAgent;
    protected override Status OnStart()
    {
        if (Self == null) return Status.Failure;

        selfAgent = Self.Value.GetComponent<NavMeshAgent>();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        selfAgent.updateRotation = Boolean.Value;
        return Status.Success;
    }
}

