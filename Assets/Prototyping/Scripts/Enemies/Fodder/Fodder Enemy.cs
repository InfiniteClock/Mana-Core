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
            Walking();
    }
    private void Walking()
    {
        float walkLerp = navAgent.velocity.magnitude / maxWalkSpeed;
        walkLerp *= AudioManager.Instance.GetSFXSound(walkSFX).volume * AudioManager.Instance.masterVolCtrl * AudioManager.Instance.sfxVolCtrl;
        walkSource.volume = walkLerp;
    }
}
