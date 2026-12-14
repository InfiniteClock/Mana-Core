using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance;

    public static Transform[] respawnPointAtSceneIndex;
    public static int sceneIndex;
    public static PlayerHealth currentPlayer;

    public GameObject playerPrefab;
    public int[] noPlayerScenes;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    private void OnLevelWasLoaded(int level)
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        sceneIndex = SceneManager.GetActiveScene().buildIndex;

        GetScenePlayer();
    }
    private void GetScenePlayer()
    {
        // Skip this if we are in a scene that should not contain a player
        for (int i = 0; i < noPlayerScenes.Length; i++)
            if (noPlayerScenes[i] == sceneIndex) return;

        // Following only happens in scenes that contain a player
        GameObject player = (GameObject)FindAnyObjectByType(typeof(PlayerHealth));
        // Create a player if none exists
        if (player == null)
        {
            GameObject p = Instantiate(playerPrefab);
            p.transform.position = Vector3.zero;
            currentPlayer = p.GetComponentInChildren<PlayerHealth>();

            if (respawnPointAtSceneIndex[sceneIndex] == null)
            {

            }
        }
        // Otherwise, track the player in scene
        else
        {
            currentPlayer = player.GetComponent<PlayerHealth>();
        }
    }

    

}
