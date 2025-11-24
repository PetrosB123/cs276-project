using UnityEngine;

public class CollisionManager : MonoBehaviour
{

    RoomManager roomManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        roomManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<RoomManager>();
    }

    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Trigger"))
        {
            TriggerCollide triggerCollide = collision.GetComponent<TriggerCollide>();
            if (triggerCollide != null)
            {
                triggerCollide.Collide();
            }
        }
        else if (collision.gameObject.CompareTag("Room"))
        {
            if (collision.gameObject != RoomManager.currentRoom)
            {
                roomManager.UpdateRoom(collision.gameObject);
            }
        }

    }
}
