using System;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    static public GameObject currentRoom;
    private SmoothCameraFollow cam;
    private GameObject player;
    void Start()
    {
        currentRoom = GameObject.FindGameObjectWithTag("Room");
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<SmoothCameraFollow>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public void UpdateRoom(GameObject newRoom)
    {
        currentRoom = newRoom;
        cam.UpdateTarget(newRoom.transform);
    }
    
}
