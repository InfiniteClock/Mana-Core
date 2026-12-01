using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SecondHandDetection", story: "Update [TargetLastPosition] and [SeeAllyWithTarget] from [TargetDetector]", category: "Action", id: "8c18044adc0e71312e8c58350cc050ab")]
public partial class SecondHandDetectionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> TargetLastPosition;
    [SerializeReference] public BlackboardVariable<bool> SeeAllyWithTarget;
    [SerializeReference] public BlackboardVariable<TargetDetector> TargetDetector;

    protected override Status OnStart()
    {
        // Defaults an unspecified interest point as where the agent already is
        if (TargetLastPosition.Value == Vector3.zero) TargetLastPosition.Value = TargetDetector.Value.transform.position;
        return Status.Running;
    }
    protected override Status OnUpdate()
    {
        Vector3 pointOfInterest = TargetDetector.Value.UpdateSecondHandDetection();

        // We have been given an actual point of interest
        if (pointOfInterest != TargetDetector.Value.eyePoint.position)
        {
            TargetLastPosition.Value = pointOfInterest;
            SeeAllyWithTarget.Value = true;
        }
        else
        {
            //TargetLastPosition.Value = TargetDetector.Value.transform.position;
            SeeAllyWithTarget.Value = false;
        }
        

        return Status.Success;
    }

}

