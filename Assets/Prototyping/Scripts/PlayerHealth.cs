using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public Transform orientation;

    [Header("Health Stats")]
    public float maxHealth;
    public float currentHealth;
    public float iFramesDuration;
    public float minCoreHealing;
    public float healDelay;
        
    private Coroutine healRoutine;

    [Header("Death / Respawning")]
    public float respawnHealth;
    public Fountain checkpointFountain;
    public Transform defaultRespawnPoint;

    public bool isDead { get; private set; }

    private Transform respawnPoint;
    private Coroutine deathRoutine;
    private Coroutine respawnRoutine;

    [Header("Feedback")]
    public Slider rightHealthBar;
    public Slider leftHealthBar;
    public Transform damageMarkerParent;
    public GameObject damageMarkerPrefab;
    [Tooltip("The duration in seconds of the hitmarker, per point of damage taken")]
    public float damageMarkerDuration;
    public AnimationCurve fadeAwayCurve;

    private float iFrameTimer;
    private CameraLook playerCam;
    private PlayerWeapons weapons;
    private void Start()
    {
        playerCam = Camera.main.GetComponent<CameraLook>();
        weapons = GetComponent<PlayerWeapons>();
        SetRespawnPoint(defaultRespawnPoint);
        // Originally spawns at its set transform position in world
        Spawn(transform);
    }
    private void Update()
    {
        if (iFrameTimer < iFramesDuration)
            iFrameTimer += Time.deltaTime;
    }
    public void TakeDamage(Vector3 dmgOrigin, float dmg = 0f)
    {
        // Can't take damage during i-frames or while dead
        if (iFrameTimer < iFramesDuration || isDead) return;
        else
            iFrameTimer = 0f;

        currentHealth -= dmg;
        rightHealthBar.value = currentHealth;
        leftHealthBar.value = currentHealth;

        StartCoroutine(DamageMarker(dmgOrigin, dmg));

        if (currentHealth < 0f)
            TriggerDeath();
    }
    private IEnumerator DamageMarker(Vector3 dmgOrigin, float dmg)
    {
        float lifeTime = damageMarkerDuration * dmg;
        float timer = 0f;

        GameObject marker = Instantiate(damageMarkerPrefab, damageMarkerParent);
        Image img = marker.GetComponent<Image>();
        Color markerCol = img.color;


        while (timer < lifeTime)
        {
            Vector3 a = orientation.forward;
            Vector3 b = dmgOrigin - orientation.position;

            float dirToOrigin = Vector3.Angle(a, b);
            dirToOrigin *= Mathf.Sign(Vector3.Dot(Vector3.up, Vector3.Cross(a, b))) * -1f;
            marker.transform.rotation = Quaternion.Euler(0f, 0f, dirToOrigin);

            markerCol.a = fadeAwayCurve.Evaluate(timer / lifeTime);
            img.color = markerCol;

            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(marker);
    }
    public void TakeHealing(float heal)
    {
        // Rounds the healing to the nearest first decimal place value then adds it to current health and clamps it within acceptable values
        float healTarget = Mathf.Max(minCoreHealing, currentHealth + Mathf.Round(heal * 10.0f) * 0.1f);
        healTarget = Mathf.Clamp(healTarget, 0f, maxHealth);

        if (healRoutine != null)
            StopCoroutine(healRoutine); healRoutine = null;
        healRoutine ??= StartCoroutine(Heal(healTarget));
    }
    private IEnumerator Heal(float healTarget)
    {
        float timer = 0f;
        float startHealth = currentHealth;

        // Sets the actual current health immediately, then shows the over-time heal effect
        currentHealth = healTarget;

        while (timer < healDelay)
        {
            float lerpedHealth = Mathf.Lerp(startHealth, healTarget, timer / healDelay);
            rightHealthBar.value = lerpedHealth;
            leftHealthBar.value = lerpedHealth;

            timer += Time.deltaTime;
            yield return null;
        }
        rightHealthBar.value = healTarget;
        leftHealthBar.value= healTarget;
        healRoutine = null;
    }
    public void TriggerDeath()
    {
        isDead = true;
        playerCam.SetActiveCam(false);
        PauseManager.Instance.OnDie(true);
    }
    public void SetCheckpoint(Fountain newFountain)
    {
        checkpointFountain = newFountain;
        SetRespawnPoint(newFountain.respawnPoint);
    }
    public void SetDefaultSpawnPoint(Transform point)
    {
        if (point != null)
            defaultRespawnPoint = point;
    }
    public void SetRespawnPoint(Transform point)
    {
        respawnPoint = point;
    }
    public void Respawn()
    {
        Spawn(respawnPoint);
        playerCam.SetActiveCam(true);
        PauseManager.Instance.OnDie(false);
    }
    private void Spawn(Transform spawnpoint)
    {
        rightHealthBar.maxValue = maxHealth;
        leftHealthBar.maxValue = maxHealth;

        // Set current health to max by default
        currentHealth = maxHealth;
        rightHealthBar.value = currentHealth;
        leftHealthBar.value = currentHealth;

        // Respawn at the set spawnpoint, or the default spawnpoint if no set spawnpoint. Set the camera orientation to match spawnpoint's
        if (spawnpoint == null)
        {
            spawnpoint = defaultRespawnPoint;
            playerCam.SetRotation(spawnpoint.localEulerAngles);
        }
        transform.position = spawnpoint.position;

        weapons.ClearWeapons();

        // Unkills the player
        isDead = false;
    }
}
