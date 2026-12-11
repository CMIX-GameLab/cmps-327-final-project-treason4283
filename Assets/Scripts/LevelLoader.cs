using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] public MasterUI mui;
    private void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            mui.doLoad = true;
            transform.position = new Vector3(transform.position.x, transform.position.y + 20f, transform.position.z);
        }
    }
}
