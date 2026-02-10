using UnityEngine;

public class blockfall : MonoBehaviour
{
    [SerializeField] GameObject block;
    [SerializeField] GameObject block1;
    [SerializeField] GameObject block2;
    void Awake() {
        block.SetActive(false);
        block1.SetActive(false);
        block2.SetActive(false);
    }
       private void OnTriggerEnter(Collider other) {
         if (other.gameObject.tag == "Player")
        {
            block.SetActive(true);
            block1.SetActive(true);
            block2.SetActive(true);
            block.GetComponent<Rigidbody>().useGravity=true;
            block1.GetComponent<Rigidbody>().useGravity=true;
            block2.GetComponent<Rigidbody>().useGravity=true;
        }
    }
}
