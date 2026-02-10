using UnityEngine;

public class MOVER : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        moveplayer();
    }
    void moveplayer()
    {
        float x=Input.GetAxis("Horizontal")*Time.deltaTime*speed;
        float z=Input.GetAxis("Vertical")*Time.deltaTime*speed;
        float y=0;
        transform.Translate(x,y,z);
    }
}
