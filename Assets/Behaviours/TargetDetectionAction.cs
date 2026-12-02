using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Target Detection", story: "Update [TargetDetector], Update [TargetDetected], Update [TargetLastPosition], and Assign [Target]", category: "Action", id: "c0c412e7b3d60b0e1a818a851a5bcfac")]
public partial class TargetDetectionAction : Action
{
    [SerializeReference] public BlackboardVariable<TargetDetector> TargetDetector;
    [SerializeReference] public BlackboardVariable<bool> TargetDetected;
    [SerializeReference] public BlackboardVariable<Vector3> TargetLastPosition;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    

    protected override Status OnUpdate()
    {
        GameObject target = TargetDetector.Value.UpdateDetectTarget();
        TargetDetected.Value = TargetDetector.Value.UpdateDetectTargetTimers(target != null);

        if (target != null)
        {
            Target.Value = target;
            TargetLastPosition.Value = Target.Value.transform.position;
            return Status.Success;
        }
        else
        {
            return Status.Failure;
        }
    }
}

