using UnityEngine;

public class FLYATPLAYER : MonoBehaviour
{
    void Awake()
    {
        gameObject.SetActive(false);
    }
    [SerializeField] float speed=5f;
    [SerializeField] Transform player;
    Vector3 playerposition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerposition=player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position=Vector3.MoveTowards(transform.position,playerposition,speed*Time.deltaTime);
        if (transform.position == playerposition)
        {
            gameObject.SetActive(false);
        }
    }
}
