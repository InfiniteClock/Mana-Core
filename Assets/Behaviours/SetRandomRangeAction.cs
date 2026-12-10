using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetRandomRange", story: "Set [Value] to random value between [Min] and [Max]", category: "Action", id: "e4d93516c53b9ef8ad477be15a2569e2")]
public partial class SetRandomRangeAction : Action
{
    [SerializeReference] public BlackboardVariable<float> Value;
    [SerializeReference] public BlackboardVariable<float> Min;
    [SerializeReference] public BlackboardVariable<float> Max;


    protected override Status OnUpdate()
    {
        Value.Value = UnityEngine.Random.Range(Min.Value, Max.Value);
        return Status.Success;
    }

}

