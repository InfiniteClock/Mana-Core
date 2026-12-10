using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "TakenDamage", story: "Has [Health] NOT been damaged in last [Time] seconds", category: "Conditions", id: "6c05fddfb4e733d28e1eac11ca00de86")]
public partial class TakenDamageCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Health> Health;
    [SerializeReference] public BlackboardVariable<float> Time;

    public override bool IsTrue()
    {
        if (Health == null || Time == null) return true;

        if (Health.Value.timeSinceDamage > Time.Value) return true;

        return false;
    }

    
}
