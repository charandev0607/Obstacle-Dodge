using UnityEngine;
using UnityEngine.SceneManagement;

public class SCORER : MonoBehaviour
{
    private void OnCollisionEnter(Collision other) {
        if (other.gameObject.tag != "Hit")
        {
            SceneManager.LoadScene(0);
        }
    }
}
