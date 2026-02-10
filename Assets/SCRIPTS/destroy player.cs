using UnityEngine;

public class destroyplayer : MonoBehaviour
{
    [SerializeField] GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Player"))
           {
                Destroy(player);
            }
        
       }
}

