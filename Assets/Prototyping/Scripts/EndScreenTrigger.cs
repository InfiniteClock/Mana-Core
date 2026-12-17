using Unity.VisualScripting;
using UnityEngine;

public class EndScreenTrigger : MonoBehaviour
{
    public GameObject endScreen;


    //detects when another object collides and turns on the end screen. 
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out PlayerHealth playerHealth))
        {
            PauseManager.Instance.OnEnd();
            playerHealth.playerCam.SetActiveCam(false);
        }
    }
}
