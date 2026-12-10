using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent (typeof(FlyerWeapon))]
[RequireComponent(typeof(NavMeshAgent))]
public class FlyerEnemy : Enemy
{
    [Header("Flyer")]
    public float climbSpeed;
    public float maxHeight;
    public float minHeight;
    public float rollTime;
    public float airTurnSpeed;

    private float agentRadius;
    private Coroutine rollRoutine;
    private Coroutine heightCheckRoutine;
    private FlyerWeapon fWeapon;
    private NavMeshAgent meshAgent;

    protected override void Start()
    {
        base.Start();
        fWeapon = GetComponent<FlyerWeapon>();

        meshAgent = GetComponent<NavMeshAgent>();
        agentRadius = meshAgent.radius;
        meshAgent.updateRotation = false;
    }
    protected override void Update()
    {
        base.Update();
        GameObject targ = targetDetector.GetDetectTarget();

        if (targ != null)
        {
            Vector3 direction = (targ.transform.position - transform.position).normalized;
            direction.y = 0f;
            Quaternion lookDir = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookDir, airTurnSpeed * Time.deltaTime);
        }
    }
    public void ChangeHeight(float newHeight)
    {
        //Debug.Log("Attempting height change to: " + newHeight);
        
        // Check that there is nothing in the way going up. Don't need to check down because of minimum height restrictions
        if (newHeight > meshAgent.height)
        {
            // If there is something in the way, restrict the new height to reach that object but not surpass it
            if (Physics.CapsuleCast(transform.position, transform.position + Vector3.up * (newHeight - agentRadius - meshAgent.height), agentRadius, Vector3.up, out RaycastHit hit))
                if (hit.distance + meshAgent.height - 1 < newHeight)
                    newHeight = meshAgent.height + hit.distance - 1;
        }

        // Clamp the new height to keep flyer within height restrictions
        newHeight = Mathf.Clamp(newHeight, minHeight, maxHeight);

        if (heightCheckRoutine != null)
        {
            StopCoroutine(heightCheckRoutine);
            heightCheckRoutine = null;
        }

        heightCheckRoutine ??= StartCoroutine(AdjustHeight(newHeight));
    }
    private IEnumerator AdjustHeight(float newHeight)
    {
        //Debug.Log("Changing height to: " + newHeight);
        float startHeight = meshAgent.height;
        float timer = 0f;
        float timeToHeight = newHeight / climbSpeed;
        
        while (timer < timeToHeight)
        {
            float currentHeight = Mathf.Lerp(startHeight, newHeight, timer / timeToHeight);
            meshAgent.baseOffset = currentHeight - 1f;
            meshAgent.height = currentHeight;

            timer += Time.deltaTime;
            yield return null;
        }
        meshAgent.baseOffset = newHeight - 1f;
        meshAgent.height = newHeight;

        heightCheckRoutine = null;
    }
    /// <summary>
    /// Triggers a coroutine that rolls the selected transform along its local z axis
    /// </summary>
    /// <param name="isClockwise">Whether to rotate clockwise or counter clockwise</param>
    public void BarrelRoll(int direction)
    {
        rollRoutine ??= StartCoroutine(Roll(rollTime, direction));
    }
    private IEnumerator Roll(float rollTime, int direction)
    {
        float timer = 0f;
        
        while (timer < rollTime)
        {
            modelParts.rotation = Quaternion.Euler(modelParts.eulerAngles.x, modelParts.eulerAngles.y, Mathf.Lerp(0f, 360f * direction, timer / rollTime));

            timer += Time.deltaTime;
            yield return null;
        }
        modelParts.rotation = Quaternion.Euler(modelParts.eulerAngles.x, modelParts.eulerAngles.y, 0f);
        
        rollRoutine = null;
    }
}
