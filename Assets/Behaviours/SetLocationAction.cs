using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Location", story: "Set [Self] [Position] to between [MinDistance] and [MaxDistance] from [CurrentTarget]", category: "Action", id: "7083d483ecf470240d2068c9e2e08229")]
public partial class SetLocationAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<float> MinDistance;
    [SerializeReference] public BlackboardVariable<float> MaxDistance;
    [SerializeReference] public BlackboardVariable<Vector3> CurrentTarget;

    private NavMeshAgent selfAgent;

    protected override Status OnStart()
    {
        selfAgent = Self.Value.GetComponent<NavMeshAgent>();
        return Status.Running;
    }
    protected override Status OnUpdate()
    {
        if (CurrentTarget.Value == null || Self.Value == null || Position.Value == null) return Status.Failure;

        // Gets the position of self and the direction to target
        Vector3 selfPos = Self.Value.transform.position;
        Vector3 direction = (selfPos - CurrentTarget.Value).normalized;

        // Get the average position along the line between target and self
        Vector3 newPos = CurrentTarget.Value + direction * (MinDistance.Value + MaxDistance.Value / 2f);
        NavMeshHit hit;

        for (int i = 0; i < 30; i++)
        {
            // Pick a random point within range of the newPos and check if it is on the navmesh
            Vector3 randomPoint = newPos + UnityEngine.Random.insideUnitSphere * MathF.Abs(MaxDistance.Value - MinDistance.Value) / 2f;

            if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
            {
                Position.Value = hit.position;
                return Status.Success;
            }
        }

        // Didn't find a point in range, so return success with self's position
        Position.Value = Self.Value.transform.position;
        return Status.Success;
    }

}

