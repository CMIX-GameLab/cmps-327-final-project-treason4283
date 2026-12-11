using UnityEngine;

public class MasterAudio : MonoBehaviour
{
    [SerializeField] public AudioSource storePlayer;
    [SerializeField] public AudioSource levelPlayer;
    [SerializeField] public AudioSource windPlayer;

    public bool inStore = false;
    public float speedDetection = 5f;

    [SerializeField] public Rigidbody playerRB;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelPlayer.enabled = false;
        storePlayer.enabled = false;
    }

    private void FixedUpdate()
    {
        if (!inStore && !levelPlayer.isPlaying) {
            storePlayer.enabled = false ;
            levelPlayer.enabled = true ;
        }
        else if (inStore && !storePlayer.isPlaying) {
            levelPlayer.enabled = false;
            storePlayer.enabled = true;
        }
        
        if(playerRB.linearVelocity.magnitude > speedDetection && !windPlayer.enabled)
        {
            windPlayer.enabled = true;
        }
        else if (playerRB.linearVelocity.magnitude <= speedDetection && windPlayer.enabled)
        {
            windPlayer.enabled = false;
        }

    }
}
