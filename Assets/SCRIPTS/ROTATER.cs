using UnityEngine;

public class ROTATER : MonoBehaviour
{
    [SerializeField] float speed=5f;
    [SerializeField] float x=0f;
    [SerializeField] float y=0f;
    [SerializeField] float z=0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(x*speed*Time.deltaTime,y*speed*Time.deltaTime,z*speed*Time.deltaTime);
    }
}
