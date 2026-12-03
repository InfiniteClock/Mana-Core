using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Search", story: "[TargetDetector] performs Search for [SearchTime]", category: "Action", id: "1c1d9d3a34889e338be8d8ed314e5e5b")]
public partial class SearchAction : Action
{
    [SerializeReference] public BlackboardVariable<TargetDetector> TargetDetector;
    [SerializeReference] public BlackboardVariable<float> SearchTime;

    protected override Status OnUpdate()
    {
        if (SearchTime > 0f)
            TargetDetector.Value.SetSearching(SearchTime.Value);
        else
            TargetDetector.Value.CancelSearching();
        return Status.Success;
    }

}

