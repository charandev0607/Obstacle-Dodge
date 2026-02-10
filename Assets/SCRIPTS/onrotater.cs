using UnityEngine;

public class onrotater : MonoBehaviour{
    
[SerializeField] float x;
    [SerializeField] float y;
    [SerializeField] float z;
    [SerializeField] float speed;
    [SerializeField] GameObject rotateOnStart;
    [SerializeField] GameObject rotateOnStart1;
    [SerializeField] GameObject rotateOnStart2;
    [SerializeField] GameObject rotateOnStart3;
    [SerializeField] GameObject rotateOnStart4;
    [SerializeField] GameObject rotateOnStart5;
    bool    shouldRotate = false;
     void Start() {
        
    }  

    void Update(){
        if (shouldRotate)
        {
            rotateOnStart.transform.Rotate(x*speed*Time.deltaTime,y*speed*Time.deltaTime,z*speed*Time.deltaTime);
            rotateOnStart1.transform.Rotate(x*speed*Time.deltaTime,y*speed*Time.deltaTime,z*speed*Time.deltaTime);
            rotateOnStart2.transform.Rotate(x*speed*Time.deltaTime,y*speed*Time.deltaTime,z*speed*Time.deltaTime);
            rotateOnStart3.transform.Rotate(x*speed*Time.deltaTime,y*speed*Time.deltaTime,z*speed*Time.deltaTime);
            rotateOnStart4.transform.Rotate(x*speed*Time.deltaTime,y*speed*Time.deltaTime,z*speed*Time.deltaTime);
            rotateOnStart5.transform.Rotate(x*speed*Time.deltaTime,y*speed*Time.deltaTime,z*speed*Time.deltaTime);
        }
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.tag == "Player")
        {
            shouldRotate = true;
        }
    }
}