using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Initialize", story: "Initializes [ReturnToPoint], [DefaultRotation], [TargetDetector], [Health], values from [Self]", category: "Action", id: "94234724e706f5ecabdbf32da60eae34")]
public partial class InitializeAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> ReturnToPoint;
    [SerializeReference] public BlackboardVariable<Vector3> DefaultRotation;
    [SerializeReference] public BlackboardVariable<TargetDetector> TargetDetector;
    [SerializeReference] public BlackboardVariable<Health> Health;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        if (Self == null) return Status.Failure;

        ReturnToPoint.Value = Self.Value.transform.position;
        DefaultRotation.Value = Self.Value.transform.localEulerAngles;
        TargetDetector.Value = Self.Value.GetComponent<TargetDetector>();
        Health.Value = Self.Value.GetComponent<Health>();

        return Status.Running;
    }
}

