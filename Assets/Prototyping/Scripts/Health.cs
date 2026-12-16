using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health Stats")]
    public float maxHealth;
    public float corpseDuration;

    public float timeSinceDamage { get; private set; }
    public bool isDead { get; private set; }
    public float currentHealth { get; private set; }
    public Vector3 hurtDirection { get; private set; }

    private float corpseTimer = 0f;

    [Header("Feedback")]
    public float flashInterval;
    public float flashDuration;
    public List<Material> hurtMats;
    public string hurtSFX;
    public string deathSFX;

    public List<Renderer> renderers { get; private set; }
    public List<Material> baseMats { get; private set; }

    private bool canTakeDamage = true;
    private Coroutine flashRoutine;
    private Coroutine deathRoutine;
    private void Awake()
    {
        // Collects EVERY MeshRenderer and associated starting Material and stores for later
        Renderer[] tempMR = GetComponentsInChildren<Renderer>();
        renderers = new List<Renderer>();
        baseMats = new List<Material>();

        foreach(Renderer r in tempMR)
        {
            renderers.Add(r);
            baseMats.Add(r.material);
        }

        // Sets health to max by default
        currentHealth = maxHealth;
    }
    private void Update()
    {
        if (currentHealth < maxHealth) timeSinceDamage += Time.deltaTime;
    }
    public void SetBaseMat(Material newMat, int index = 0)
    {
        baseMats[index] = newMat;
        if (flashRoutine == null)
        {
            // Resets the base materials of each MeshRenderer 
            for (int i = 0; i < renderers.Count; i++)
            {
                renderers[i].material = baseMats[i];
            }
        }
    }
    /// <summary>
    /// Returns the index of a meshrenderer stored in MeshRenderers list, or -1 if target cannot be found
    /// </summary>
    /// <param name="targetRender">The meshrenderer you want the index of from the list</param>
    /// <returns>The index of targetMR, or -1 if not found</returns>
    public int GetMeshRendererIndex(Renderer targetRender)
    {
        int targetIndex = -1;
        if (renderers.Count < 1) return -1;
        foreach(Renderer r in renderers)
        {
            if (targetRender == r) {
                targetIndex = renderers.IndexOf(r);
                break;
            }
        }
        return targetIndex;
    }
    public void TakeDamage(Vector3 origin, float dmg = 0f)
    {
        // This script returns if target cannot take damage
        if (!canTakeDamage) return;

        currentHealth -= dmg;

        // Only plays damage feedback if the enemy is still alive
        if (currentHealth > 0)
        {
            timeSinceDamage = 0f;
            hurtDirection = origin;
            //Debug.Log("Hurt from: " + hurtDirection.ToString());
            flashRoutine ??= StartCoroutine(DamageFeedback(flashDuration));
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(hurtSFX);
        }
        // Triggers death 
        else
            TriggerDeath();
    }
    private IEnumerator DamageFeedback(float duration)
    {
        float timer = 0f;
        int index = 0;
        while (timer < duration)
        {
            // Sets each MeshRenderer's materials to the current index's hurt material
            foreach(Renderer r in renderers)
            {
                r.material = hurtMats[index];
            }
            // Increases the index by 1, or resets to beginning if at the end
            index++;
            if (index > hurtMats.Count - 1) index = 0;

            // Delay until the next interval to change the hit box
            yield return new WaitForSeconds(flashInterval);
            timer += flashInterval;
        }

        // Resets the base materials of each MeshRenderer 
        for (int i = 0; i < renderers.Count; i++)
        {
            renderers[i].material = baseMats[i];
        }

        // Ends the routine by making it null, allowing it to be activated again
        flashRoutine = null;
    }
    protected void TriggerDeath()
    {
        foreach (Renderer r in renderers)
        {
            r.material = hurtMats[0];
        }
        deathRoutine ??= StartCoroutine(WhileDead());
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(deathSFX);
    }
    protected void DeathThroes() { }
    private IEnumerator WhileDead()
    {
        canTakeDamage = false;
        isDead = true;
        while (corpseTimer < corpseDuration)
        {
            // Do things that need to happen during death here
            DeathThroes();
            corpseTimer += Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}
