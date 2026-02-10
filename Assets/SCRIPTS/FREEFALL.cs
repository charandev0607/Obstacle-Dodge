using UnityEngine;

public class DROPPER : MonoBehaviour
{
    [SerializeField] GameObject plane;
     private void OnTriggerEnter(Collider other) {
        if (other.gameObject.tag == "Player")
        {
            plane.GetComponent<Renderer>().material.color= Color.red;
            plane.GetComponent<Rigidbody>().useGravity=true;
        }
     }
}