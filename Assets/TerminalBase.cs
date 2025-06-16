using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerminalBase : MonoBehaviour, InteractibleInterface
{

    public GameObject Canvas;

    public void EndInteraction(GameObject Caller)
    {
        Canvas.SetActive(false);
        Cursor.lockState = Canvas.activeSelf ? CursorLockMode.None : CursorLockMode.Locked;
    }

    public void OnInteract(GameObject caller)
    {
        Canvas.SetActive(!Canvas.activeSelf);
        Cursor.lockState = Canvas.activeSelf ? CursorLockMode.None : CursorLockMode.Locked; 
    }

    // Start is called before the first frame update
    
}
