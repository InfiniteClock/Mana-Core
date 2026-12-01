using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "HealthChangeDetection", story: "Update [PrimaryState] and [TargetLastPosition] from [Health] changes", category: "Action", id: "005095e2b95ecc0f81f00cbd4d473d9f")]
public partial class HealthChangeDetectionAction : Action
{
    [SerializeReference] public BlackboardVariable<FodderPrimaryState> PrimaryState;
    [SerializeReference] public BlackboardVariable<Health> Health;
    [SerializeReference] public BlackboardVariable<Vector3> TargetLastPosition;

    private Vector3 lastHurtDirection = Vector3.zero;
    protected override Status OnUpdate()
    {
        // If this agent is hurt from a new source, we detect that
        if (Health.Value.hurtDirection != lastHurtDirection)
        {
            // If not already looking at the damage source, make it the point of interest
            if (PrimaryState.Value != FodderPrimaryState.Alert)
            {
                Debug.Log("Detected taking damage!");
                PrimaryState.Value = FodderPrimaryState.Searching;
                TargetLastPosition.Value = Health.Value.hurtDirection;
            }
            
            // Update the last hurt direction and return this action as a success
            lastHurtDirection = Health.Value.hurtDirection;
            return Status.Success;
        }
        // Otherwise, return this action as a failure because it didn't detect any change
        else
        {
            return Status.Failure;
        }
    }

}

