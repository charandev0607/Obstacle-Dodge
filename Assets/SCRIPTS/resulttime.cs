using UnityEngine;

public class resulttime : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.tag == "Player")
        {
            float time= Time.time;
            Debug.Log("Best Time: 33.1399");
            Debug.Log("Time :"+time);
            
        }
    }
}
