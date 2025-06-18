using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportOnInteract : MonoBehaviour
{
    public GameObject VisualTerm;

    public GameObject AudioTerm;

    public GameObject InfoTerm;

    public LayerMask AudioTerminal;

    public LayerMask InfoTerminal;
    public LayerMask TerminalMask;

    public LayerMask VisualTerminal;

    private bool lookingaudio;

    private bool interacting;

    private bool lookinginfo;

    private bool lookingvisual;

    public GameObject interacticon;

    public bool usingterminal = false;

    Rigidbody rb;
    private Camera CachedCamera;
    private GameObject ActiveTerminal;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        interacting = false;
        CachedCamera = Camera.main;
    }

    public void clearinteract(GameObject Terminal, bool bToggle = false)
    {
        Terminal.SetActive(bToggle);
        Cursor.lockState = bToggle? CursorLockMode.None : CursorLockMode.Locked;
        interacting = bToggle;
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit outHit;
        if(Physics.Raycast(transform.position, CachedCamera.transform.forward, out outHit, 25f, TerminalMask))
        {
            Debug.Log($"Hitting Terminal");
            interacticon.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (ActiveTerminal != null)
                {
                    ActiveTerminal.GetComponent<InteractibleInterface>().EndInteraction(gameObject);
                }

                outHit.collider.gameObject.GetComponent<InteractibleInterface>().OnInteract(gameObject);
                ActiveTerminal = outHit.collider.gameObject;

                return;
            }

        }
        else
        {
            interacticon.SetActive(false);
        }

        /*



        // AUDIO TERMINAL

        lookingaudio = Physics.Raycast(transform.position, CachedCamera.transform.forward, AudioTerminal);
        Debug.DrawRay(transform.position, CachedCamera.transform.forward);

        if (lookingaudio)
        {
            interacticon.SetActive(true);
            Debug.Log("audiointeractaudio");
        }

        else
        {
            interacticon.SetActive(false);
            Debug.Log("audiointeractfalse");
        }

        if (!interacting & lookingaudio & Input.GetKeyDown(KeyCode.E))
        {
            clearinteract(AudioTerm, true);

        }


        // INFO TERMINAL

        lookinginfo = Physics.Raycast(transform.position, Camera.main.transform.forward, InfoTerminal);

        if (lookinginfo)
        {
            interacticon.SetActive(true);
            Debug.Log("infointeracttrue");

        }

        else
        {
            interacticon.SetActive(false);
            Debug.Log("infointeractfalse");
        }

        if (!interacting & lookinginfo & Input.GetKeyDown(KeyCode.E))
        {
            clearinteract(InfoTerm, true);

        }


        // VISUAL TERMINAL

        lookingvisual = Physics.Raycast(transform.position, Camera.main.transform.forward, VisualTerminal);

        if (lookingvisual)
        {
            interacticon.SetActive(true);
            
        }

        else
        {
            interacticon.SetActive(false);
            
        }

        if (!interacting & lookingvisual & Input.GetKeyDown(KeyCode.E))
        {
            clearinteract(VisualTerm, true);
        }

        */

        

  

    }

 
}
