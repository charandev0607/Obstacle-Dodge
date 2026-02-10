using UnityEngine;

public class OBJECTHIT : MonoBehaviour
{
    private void OnCollisionEnter(Collision other) {
        if (other.gameObject.tag == "Player")
        {
            GetComponent<Renderer>().material.color = Color.red;
            gameObject.tag="Hit";
        }
    }
}
