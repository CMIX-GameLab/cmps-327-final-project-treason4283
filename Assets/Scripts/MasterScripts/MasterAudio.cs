using UnityEngine;
using UnityEngine.InputSystem;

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
        levelPlayer.enabled = true;
        storePlayer.enabled = true;
    }

    private void FixedUpdate()
    {
        if (!inStore && !levelPlayer.isPlaying) {
            storePlayer.Stop();
            levelPlayer.Play();
        }
        else if (inStore && !storePlayer.isPlaying) {
            levelPlayer.Stop();
            storePlayer.Play();
        }
        
        if(playerRB.linearVelocity.magnitude > speedDetection && !windPlayer.enabled)
        {
            windPlayer.Play();
        }
        else if (playerRB.linearVelocity.magnitude <= speedDetection && windPlayer.enabled)
        {
            windPlayer.Stop();
        }

    }
}
