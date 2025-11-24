using UnityEngine;

public class TriggerableDoor : MonoBehaviour
{
    public Triggerable triggerable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        triggerable = Instantiate(triggerable);
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<BoxCollider2D>().enabled = triggerable.IsLocked();
        GetComponent<SpriteRenderer>().enabled = triggerable.IsLocked();
    }

    public void Toggle()
    {
        triggerable.Toggle();
    }

    public bool IsLocked() => triggerable.IsLocked();
}
