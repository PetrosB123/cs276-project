using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnlockerBehavior : MonoBehaviour
{
    public GameObject triggerableObject;
    public Unlocker unlocker;
    public List<GameObject> unlockerObjects;
    private List<Unlocker> unlockers;
    public InputAction activate;
    public bool playerInRange = false;
    private bool isSubscribed = false;
    [SerializeField] GameObject mainUnlocker;
    private bool unlocked = false;
    public GameObject toggleLight;
    void Start()
    {
        unlocker = Instantiate(unlocker);
        unlockers = new List<Unlocker>();
        foreach (GameObject unlocker in unlockerObjects)
        {
            Unlocker unlocker1 = unlocker.GetComponent<UnlockerBehavior>().unlocker;
            if (unlocker1 != null)
            {
                unlockers.Add(unlocker1);
            }
        }
    } 

    private void OnDisable()
    {
        // Ensure we clean up if this object is disabled while subscribed
        if (isSubscribed && activate != null)
        {
            activate.performed -= OnActivate;
            activate.Disable();
            isSubscribed = false;
        }
    }

    private void OnActivate(InputAction.CallbackContext context)
    {
        if (playerInRange)
        {
            unlocker.Toggle();
            transform.Rotate(new Vector3(0, 180, 0));
            toggleLight.GetComponent<ToggleIndicator>().Evaluate(unlocker.IsActive());

            mainUnlocker.GetComponent<UnlockerBehavior>().Unlock();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            // Only enable and subscribe when player enters this unlocker's range
            if (activate != null && !isSubscribed)
            {
                activate.Enable();
                activate.performed += OnActivate;
                isSubscribed = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            // Unsubscribe and disable when player leaves range
            if (activate != null && isSubscribed)
            {
                activate.performed -= OnActivate;
                activate.Disable();
                isSubscribed = false;
            }
        }
    }

    public void Unlock()
    {
        unlocked = unlockers.All(u => u.IsActive());
        foreach (Unlocker unlocker in unlockers)
        {Debug.Log(unlocker.IsActive());}

        TriggerableDoor triggerable = triggerableObject.GetComponent<TriggerableDoor>();
        if (unlocked)
        {
            // If the door is currently locked and all unlockers are active, activate (unlock) it.
            if (triggerable.IsLocked())
            {
                triggerable.Toggle();
            }
        }
        else
        {
            if (!triggerable.IsLocked())
            {
                triggerable.Toggle();
            }
        }
    }
}
