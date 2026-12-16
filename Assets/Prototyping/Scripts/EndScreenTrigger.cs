using Unity.VisualScripting;
using UnityEngine;

public class EndScreenTrigger : MonoBehaviour
{
    public GameObject endScreen;


    //detects when another object collides and turns on the end screen. 
    private void OnTriggerEnter(Collider other)
    {
        endScreen.SetActive(true);
    }
}
