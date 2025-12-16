using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitchTrigger : MonoBehaviour
{
     public Transform newCameraTarget;
     public PlayerMoving oldPlayer;
     public OwlMoving newPlayer;
    private CameraFollowing cameraFollow;
    private bool triggered = false;
    // Start is called before the first frame update
    void Start()
    {
        cameraFollow = Camera.main.GetComponent<CameraFollowing>();
        newPlayer.enabled = false;
    }
 void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (other.CompareTag("Player"))
        {
            oldPlayer.StopMovement();
            oldPlayer.enabled = false;
            newPlayer.enabled = true;
            cameraFollow.SetTarget(newCameraTarget);
            triggered = true;
        }
    }
    
    // Update is called once per frame
    void Update()
    {
       
    }
}
