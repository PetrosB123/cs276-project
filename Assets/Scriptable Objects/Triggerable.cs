using UnityEngine;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Timeline;

[CreateAssetMenu(fileName = "Triggerable", menuName = "Scriptable Objects/Triggerable")]

public class Triggerable : ScriptableObject
{
    public bool locked = true;
    public virtual void Toggle()
    {
        if (locked)
        {
            locked = false;
        }
        else
        {
            locked = true;
        }
    }

    public virtual void Open()
    {
        
    }

    public bool IsLocked() => locked;
}
