using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface InteractibleInterface
{
    public abstract void OnInteract(GameObject caller);

    public abstract void EndInteraction(GameObject Caller);
    

}
