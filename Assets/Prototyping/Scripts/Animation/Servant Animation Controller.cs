using System;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;

public class ServantAnimationController : MonoBehaviour
{

    [SerializeField]private Animator animationController;
    private BehaviorGraphAgent agent;
    [SerializeField] private BlackboardVariable<FodderSecondaryState> fSecondaryState;
    [SerializeField] private BlackboardVariable<FodderPrimaryState> fPrimaryState;
    [SerializeField] private bool TurnOnDebugger;
    private bool exploded;

    void Awake()
    {
        agent = GetComponent<BehaviorGraphAgent>();
        agent.GetVariable("SecondaryState", out fSecondaryState);
        agent.GetVariable("PrimaryState", out fPrimaryState);
    }

    public Animator GetAnimator()
    {
        return animationController;
    }

    void Update()
    {

        if (TurnOnDebugger)
        {
        Debug.Log(fPrimaryState.Value);
        Debug.Log(fSecondaryState.Value);
        }

        if (fSecondaryState.Value == FodderSecondaryState.Melee)
        {
            animationController.SetInteger("Current State", 4);
            return;
        }

        if(fSecondaryState.Value == FodderSecondaryState.Prime)
        {
            animationController.SetInteger("Current State", 5);
            Invoke(nameof(SelfExplosion), 1f);
        }

        if(animationController.GetFloat("SpeedMagnitude") >= 0.2f)
        {

            if(fSecondaryState.Value == FodderSecondaryState.Prime)
            {
                animationController.SetInteger("Current State", 3);
                return;
            } else
            {
                animationController.SetInteger("Current State", 2);
                return;
            }
        }

        if (fPrimaryState.Value == FodderPrimaryState.Alert)
        {
            animationController.SetBool("Alerted", true);

            if(animationController.GetFloat("SpeedMagnitude") <= 0.1f && fSecondaryState.Value != FodderSecondaryState.Melee && fSecondaryState.Value != FodderSecondaryState.Prime)
            {
                animationController.SetInteger("Current State", 1);
            }


        } else if (fPrimaryState.Value == FodderPrimaryState.Patrol)
        {
            if (fSecondaryState.Value == FodderSecondaryState.Waiting)
            {
                animationController.SetInteger("Current State", 1);
            }

        } else if (fPrimaryState.Value == FodderPrimaryState.Searching)
        {
            if (fSecondaryState.Value == FodderSecondaryState.Waiting)
            {
                animationController.SetInteger("Current State", 1);
            }

        } else if (fPrimaryState.Value == FodderPrimaryState.Idle)
        {
            animationController.SetBool("Alerted", false);
            animationController.SetInteger("Current State", 1);

        } 
    }

    private void SelfExplosion()
    {
        exploded = true;
        return;
    }

}
