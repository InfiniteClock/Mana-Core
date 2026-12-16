using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent (typeof(FodderFlame))]
[RequireComponent (typeof(FodderMelee))]
[RequireComponent(typeof(FodderExplode))]
public class FodderEnemy : Enemy
{
    [Header("SFX")]
    public float maxWalkSpeed;
    public string walkSFX;
    public string crankSFX;
    public string burnSFX;
    public string hissSFX;

    private NavMeshAgent navAgent;
    private BehaviorGraphAgent agent;
    private BlackboardVariable<FodderSecondaryState> fSecondState;

    private AudioSource walkSource;
    private AudioSource burnSource;
    private AudioSource hissSource;

    private bool hasCranked;
    float crankTimer;
    private float walkVolume;
    private FodderFlame fFlame;
    private FodderMelee fMelee;
    private FodderExplode fExplode;
    protected override void Start()
    {
        base.Start();
        navAgent = GetComponent<NavMeshAgent>();
        fFlame = GetComponent<FodderFlame>();
        fMelee = GetComponent<FodderMelee>();
        fExplode = GetComponent<FodderExplode>();
        agent = GetComponent<BehaviorGraphAgent>();

        agent.GetVariable("SecondaryState", out fSecondState);

        if (AudioManager.Instance != null)
        {
            GameObject moveObj = Instantiate(AudioManager.Instance.sfxPrefab, transform);
            walkSource = AudioManager.Instance.PlayReplaceableSFX(walkSFX, moveObj, transform);
            walkSource.spatialBlend = 1f;
            walkSource.maxDistance = targetDetector.maxDetectRange * 5f;

            GameObject burnObj = Instantiate(AudioManager.Instance.sfxPrefab, transform);
            burnSource = AudioManager.Instance.PlayReplaceableSFX(burnSFX, burnObj, transform);
            burnSource.spatialBlend = 1f;
            burnSource.maxDistance = targetDetector.maxDetectRange;

            GameObject hissObj = Instantiate(AudioManager.Instance.sfxPrefab, transform);
            hissSource = AudioManager.Instance.PlayReplaceableSFX(hissSFX, hissObj, transform);
            hissSource.spatialBlend = 1f;
            hissSource.maxDistance = targetDetector.maxDetectRange * 2f;
            hissSource.volume = 0f;
        }
    }
    protected override void Update()
    {
        if (!hasTriggeredDeath && health.isDead)
        {
            // Ensures that a primed enemy will explode upon death
            if (fSecondState.Value == FodderSecondaryState.Prime)
                fExplode.Detonate();
            Die();
            return;
        }

        if (AudioManager.Instance != null)
        {
            Walking();
            CrankAndHiss();
        }
    }
    private void Walking()
    {
        float walkLerp = navAgent.velocity.magnitude / maxWalkSpeed;
        walkLerp *= AudioManager.Instance.GetSFXSound(walkSFX).volume * AudioManager.Instance.masterVolCtrl * AudioManager.Instance.sfxVolCtrl;
        walkSource.volume = walkLerp;
    }
    private void CrankAndHiss()
    {
        if (fSecondState != FodderSecondaryState.Prime && fSecondState != FodderSecondaryState.Explode)
        {
            hissSource.volume = 0f;
            return;
        }

        if (!hasCranked)
        {
            AudioManager.Instance.PlaySFX(crankSFX);
            crankTimer = 0f;
            hasCranked = true;
        }
        else
        {
            float hissLengthMax = AudioManager.Instance.GetSFXSound(crankSFX).clip.length;
            if (crankTimer < hissLengthMax)
            {
                crankTimer += Time.deltaTime;
                hissSource.volume = AudioManager.Instance.GetSFXSound(hissSFX).volume * AudioManager.Instance.masterVolCtrl * AudioManager.Instance.sfxVolCtrl * crankTimer / hissLengthMax;
            }
            else
            {
                hissSource.volume = AudioManager.Instance.GetSFXSound(hissSFX).volume * AudioManager.Instance.masterVolCtrl * AudioManager.Instance.sfxVolCtrl;
            }           
        }


    }
}
