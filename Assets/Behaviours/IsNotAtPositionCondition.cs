using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsNotAtPosition", story: "Checks if [Self] is not at [Position]", category: "Conditions", id: "22fb206b53a3bb2f3f0d6fc86c81c651")]
public partial class IsNotAtPositionCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    public override bool IsTrue()
    {
        if (Self == null || Position == null) return true;

        if (Vector3.Distance(Self.Value.transform.position, Position.Value) > 0.1f) return true;

        return false;
    }
}
