using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateWeaponTarget", story: "Update [EnemyWeapon] target from [CurrentTarget] or [TargetLastPosition]", category: "Action", id: "233a7e4457ff582d9099c3f21b2878d1")]
public partial class UpdateWeaponTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyWeapon> EnemyWeapon;
    [SerializeReference] public BlackboardVariable<GameObject> CurrentTarget;
    [SerializeReference] public BlackboardVariable<Vector3> TargetLastPosition;


    protected override Status OnUpdate()
    {
        if (EnemyWeapon == null) return Status.Failure;

        // Aims at the target if they can...
        if (CurrentTarget.Value != null && TargetLastPosition != null)
            EnemyWeapon.Value.target = TargetLastPosition.Value;
        // Or aims at their last known position if they know that...
        else if (TargetLastPosition != null)
            EnemyWeapon.Value.target = TargetLastPosition.Value;
        // Or just aims straight ahead whereever they are already looking
        else
            EnemyWeapon.Value.target = EnemyWeapon.Value.projectileSpawnPoint.position + EnemyWeapon.Value.projectileSpawnPoint.forward;

        return Status.Success;
    }

}

