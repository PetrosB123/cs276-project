using UnityEngine;

public class RoomObject : MonoBehaviour
{
    [SerializeField] public bool directional;
    [SerializeField] public bool randomFlip;

    void Update()
    {
        
    }

    public void Initialize(GameObject previousRoom)
    {
        if (directional)
        {
            float xDiff = previousRoom.transform.position.x - transform.position.x;
            float yDiff = previousRoom.transform.position.y - transform.position.y;
            if (xDiff > 1)
            {
                transform.eulerAngles = new Vector3(0, 0, 90);
            }
            else if (xDiff < -1)
            {
                 transform.eulerAngles = new Vector3(0, 0, -90);
            }
            if (yDiff > 1)
            {
                transform.eulerAngles = new Vector3(0, 0, 180);
            }
            else if (yDiff < -1)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
            }
        }
        if (randomFlip)
        {
            if (Random.Range(0, 2) == 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        SetupTriggers();
    }

    private void SetupTriggers()
    {
        GameObject Triggers = Resources.Load("Prefabs/Triggers") as GameObject;
        GameObject TriggersObject = (GameObject) Instantiate(Triggers, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, parent: this.transform);
        foreach (Transform childTransform in TriggersObject.transform)
        {
        TriggerCollide triggerCollide = childTransform.GetComponent<TriggerCollide>();
        triggerCollide.SetParent(gameObject);
        }
    }
}
