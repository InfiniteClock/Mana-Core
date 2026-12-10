using System.Collections;
using Unity.Behavior;
using UnityEngine;

public class TargetDetector : MonoBehaviour
{

    [Header("Detection")]
    public GameObject target;
    public Transform eyePoint;
    [Tooltip("Deg/s")]
    public float headTurnSpeed;
    [Min(1f)]
    public float maxDetectRange;
    [Min(0f)]
    public float minDetectRange;
    [Range(0f, 180f)]
    public float detectAngle;
    public LayerMask detectionBlockingLayers;

    private float spotTimer;
    private float loseTimer;
    private PlayerMovement targetPlayer;
    private Coroutine searchRoutine;
    private GameObject detectedTarget;

    [Header("Searching")]
    public float searchStareDelay;
    public float searchTurnSpeed;
    public float timeToDetect;
    public float timeToLoseDetection;
    [Tooltip("Degrees of rotation in either direction to search. At 360+, does a full spin instead of back and forth.")]
    public float searchSwivelRadius;
    [Tooltip("The increase to detection ranges after spotting the player")]
    public float detectionMultiplier;
    [Tooltip("The detection angle after spotting the player")]
    public float postDetectionAngle;
    public LayerMask enemyLayermask;

    private bool isSearching;
    private float sightRange;
    private float smellRange;
    private float currentDetectAngle;
    private Vector3 targetLastKnownPos;

    [Header("Feedback")]
    public Light spotLight;
    public Light pointLight;

    [HideInInspector]
    public bool spottedTarget;

    [Header("Status Effects")]
    public float confusionDuration;
    public bool isConfused;

    private float confusionTimer;
    private Vector3 defaultRotation;
    private void Start()
    {
        defaultRotation = eyePoint.transform.localEulerAngles;
        SetTarget(target);
        sightRange = maxDetectRange;
        smellRange = minDetectRange;
        currentDetectAngle = detectAngle;

        spotLight.range = sightRange;
        spotLight.spotAngle = detectAngle;
        spotLight.innerSpotAngle = detectAngle;
        pointLight.range = smellRange;

        loseTimer = timeToLoseDetection;
    }
    private void FixedUpdate()
    {
        detectedTarget = UpdateDetectTarget();
    }
    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
        newTarget.TryGetComponent(out targetPlayer);
    }

    private GameObject UpdateDetectTarget()
    {
        // Cannot detect player if confused or player is cloaked
        if (CheckConfusion()) return null;
        if (targetPlayer != null) 
            if (targetPlayer.isCloaked) return null;

        // Get distance to target
        Vector3 vectToTarget = target.transform.position - eyePoint.position;
        float distToTarget = vectToTarget.magnitude;

        // Cannot detect target if outside of detection range
        if (distToTarget > sightRange) return null;

        // Cannot detect target if within the max range, but outside the min range and sightline angle
        float angle = Vector3.Angle(eyePoint.transform.forward, vectToTarget);
        if (angle > currentDetectAngle / 2f && distToTarget > smellRange) return null;

        // Lastly, cannot detect target through terrain
        return Physics.Raycast(eyePoint.position, vectToTarget.normalized, distToTarget, detectionBlockingLayers) ? null : target;

    }
    public GameObject GetDetectTarget()
    {
        return detectedTarget;
    }
    public Vector3 UpdateSecondHandDetection()
    {
        Vector3 positionOfInterest = eyePoint.position;

        // Cannot detect anything if confused
        if (CheckConfusion()) return positionOfInterest;

        // Get all nearby enemies and check if any of them have a target
        Collider[] nearbyEnemies = Physics.OverlapSphere(eyePoint.position, sightRange, enemyLayermask);
        for (int i = 0; i < nearbyEnemies.Length; i++)
        {
            // Skips its own collider
            if (nearbyEnemies[i] == GetComponent<Collider>()) continue;
            // Can't see through walls
            if (Physics.Raycast(eyePoint.position, (nearbyEnemies[i].transform.position - eyePoint.position).normalized, sightRange, detectionBlockingLayers)) continue;

            // Must have behaviour graph component
            if (nearbyEnemies[i].TryGetComponent(out BehaviorGraphAgent enemyAgent))
            {
                // Must be able to see the target
                if (enemyAgent.GetVariable("SeeTarget", out BlackboardVariable<bool> seeTarget))
                {
                    if (!seeTarget) continue;

                    // Must have a current target variable within that graph
                    if (enemyAgent.GetVariable("CurrentTarget", out BlackboardVariable<GameObject> target))
                    {
                        // The current target must not be null to be considered
                        if (target != null && target.Value != null)
                        {
                            // The current target must be closer to this enemy than any others we have detected who also have one
                            if (positionOfInterest == eyePoint.position)
                            {
                                // This is our most useful ally and we should follow to their target
                                positionOfInterest = target.Value.transform.position;
                                // We have our target to be interested in, so no need to check the remaining enemies
                                break;
                            }
                        }
                    }
                }
            }
        }
        //Debug.Log(gameObject.name + " has detected " + nearbyEnemies.Length + " nearby allies, " + (positionOfInterest != eyePoint.position ? "and they have a position of interest!" : "but they cannot see the target either!"));
        return positionOfInterest;
    }
    /// <summary>
    /// Determines if the target has been seen long enough to spot, or not seen long enough to lose. This creates small delays in decision making to smooth out AI behaviour
    /// </summary>
    /// <param name="detectsTarget">True if able to detect the target. False if not</param>
    /// <returns>True if spotted the target or losing the target. False if lost or spotting the target.</returns>
    public bool UpdateDetectTargetTimers(bool detectsTarget)
    {
        // Cannot detect player if confused or player is cloaked
        if (CheckConfusion())
        {
            spotTimer = 0f;
            loseTimer = timeToLoseDetection;
            spotLight.color = Color.purple;
            detectsTarget = false;
        }

        if (targetPlayer != null)
            if (targetPlayer.isCloaked)
            {
                spotTimer = 0f;
                loseTimer = timeToLoseDetection;
                spotLight.color = Color.mediumPurple;
                detectsTarget = false;
            }

        // There is currently a line of sight to the target
        if (detectsTarget)
        {
            // Reduce the loseTimer since we can see them
            if (loseTimer > 0f) loseTimer -= Time.deltaTime;

            // Is spotting target
            if (spotTimer < timeToDetect)
            {
                spotLight.color = Color.orange;
                spotTimer += Time.deltaTime;
                spottedTarget = false;
                return false;
            }
            // Has spotted target
            else
            {
                spotLight.color = Color.red;

                // We have spotted them, so reset the loseTimer
                loseTimer = 0f;
                
                // Update the target's last known position
                targetLastKnownPos = target.transform.position;

                // Update the sight and smell range
                sightRange = maxDetectRange * detectionMultiplier;
                smellRange = minDetectRange * detectionMultiplier;
                currentDetectAngle = postDetectionAngle;

                // Try to follow them with head
                SmoothLookAt(targetLastKnownPos);
                spottedTarget = true;
                return true;
            }

        }
        // There is NOT currently a line of sight to the target
        else
        {
            // Reduce the spotTimer since we can't see them
            if (spotTimer > 0f) spotTimer -= Time.deltaTime;

            // Is losing target
            if (loseTimer < timeToLoseDetection)
            {
                spotLight.color = Color.orchid;
                loseTimer += Time.deltaTime;

                // Try to follow them with head
                SmoothLookAt(targetLastKnownPos);
                spottedTarget = false;
                return true;
            }
            // Has lost target
            else
            {
                spotLight.color = Color.white;
                // We have lost them, so reset the spotTimer
                spotTimer = 0f;
                spottedTarget = false;
                //eyePoint.transform.localEulerAngles = defaultRotation;
                return false;
            }
        }
    }
    private void SmoothLookAt(Vector3 targ)
    {
        // Must have target to look at
        if (target == null) return;

        // Calculate direction to target. Cannot continue with a zero-length direction vector
        Vector3 direction = targ - eyePoint.position;
        if (direction.sqrMagnitude < Mathf.Epsilon) return;

        Quaternion lookRot = Quaternion.LookRotation(direction);

        eyePoint.rotation = Quaternion.RotateTowards(eyePoint.rotation, lookRot, headTurnSpeed * Time.deltaTime);
    }
    public void SetSearching(float searchTime)
    {
        isSearching = true;

        searchRoutine ??= StartCoroutine(Search(searchTime));
    }
    private IEnumerator Search(float searchTime)
    {
        float timer = 0f;
        float currentRotation = eyePoint.localEulerAngles.y;

        // Gets a random direction to start the search pattern in
        int direction = Random.Range(0, 2) * 2 - 1;

        while (isSearching && timer < searchTime)
        {
            // Spend the first section of the search staring where the target used to be
            if (timer < searchStareDelay)
            {
                //SmoothLookAt(targetLastKnownPos);
            }
            else
            {
                // Rotates in the current direction by set speed
                if (currentRotation < searchSwivelRadius)
                {
                    currentRotation += searchTurnSpeed * Time.deltaTime;
                }
                // If the search swivel is a full circle or more, then no need to flip direction. Just reset the rotation
                else if (searchSwivelRadius >= 360f)
                {
                    currentRotation = 0f;
                }
                // Otherwise flip the direction so it can continue the other way
                else
                {
                    // Flips the direction
                    direction *= -1;
                    // Sets the rotation to negative max swivel before turning the other direction
                    currentRotation *= -1f;
                }

                eyePoint.localEulerAngles = new Vector3(0f, currentRotation * direction, 0f);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        // Haven't located them, so return to base detection ranges
        sightRange = maxDetectRange;
        smellRange = minDetectRange;
        currentDetectAngle = detectAngle;

        CancelSearching();
    }
    public void CancelSearching()
    {
        isSearching = false;
        if (searchRoutine != null)
        {
            eyePoint.localEulerAngles = defaultRotation;
            StopCoroutine(searchRoutine);
            searchRoutine = null;
        }
        else
            SmoothLookAt(target.transform.position);
    }
    public void SetConfused()
    {
        // If not already confused, become confused
        if (!isConfused)
            isConfused = true;
        // Allows resetting the confusion timer just slightly before it would otherwise end if still in the effect
        else if (confusionTimer <= 0.1f)
            confusionTimer = confusionDuration;
    }
    private bool CheckConfusion()
    {
        if (confusionTimer > 0f)
        {
            confusionTimer -= Time.deltaTime;
            return isConfused = true;
        }
        else
        {
            return isConfused = false;
        }
    }
    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            // Draws max radius of detection
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(eyePoint.position, sightRange);

            // Draws minimum area of detection
            if (spottedTarget)
                Gizmos.color = Color.tomato;
            else
                Gizmos.color = Color.wheat;
            Gizmos.DrawWireSphere(eyePoint.position, smellRange);

            // Draws angle between min and max radius of detection
            Vector3 rightSideLine = Quaternion.Euler(0f, currentDetectAngle / 2f, 0f) * eyePoint.transform.forward;
            Vector3 leftSideLine = Quaternion.Euler(0f, -currentDetectAngle / 2f, 0f) * eyePoint.transform.forward;
            Gizmos.DrawLine(eyePoint.position + rightSideLine * smellRange, eyePoint.position + rightSideLine * sightRange);
            Gizmos.DrawLine(eyePoint.position + leftSideLine * smellRange, eyePoint.position + leftSideLine * sightRange);
        }
        else
        {
            // Draws max radius of detection
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(eyePoint.position, maxDetectRange);

            // Draws minimum area of detection
            if (spottedTarget)
                Gizmos.color = Color.tomato;
            else
                Gizmos.color = Color.wheat;
            Gizmos.DrawWireSphere(eyePoint.position, minDetectRange);

            // Draws angle between min and max radius of detection
            Vector3 rightSideLine = Quaternion.Euler(0f, detectAngle / 2f, 0f) * eyePoint.transform.forward;
            Vector3 leftSideLine = Quaternion.Euler(0f, -detectAngle / 2f, 0f) * eyePoint.transform.forward;
            Vector3 topSideLine = Quaternion.Euler(detectAngle / 2f, 0f, 0f) * eyePoint.transform.forward;
            Vector3 botSideLine = Quaternion.Euler(-detectAngle / 2f, 0f, 0f) * eyePoint.transform.forward;

            Gizmos.DrawLine(eyePoint.position + rightSideLine * minDetectRange, eyePoint.position + rightSideLine * maxDetectRange);
            Gizmos.DrawLine(eyePoint.position + leftSideLine * minDetectRange, eyePoint.position + leftSideLine * maxDetectRange);
            Gizmos.DrawLine(eyePoint.position + topSideLine * minDetectRange, eyePoint.position + topSideLine * maxDetectRange);
            Gizmos.DrawLine(eyePoint.position + botSideLine * minDetectRange, eyePoint.position + botSideLine * maxDetectRange);
        }
    }
}
