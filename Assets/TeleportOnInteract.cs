using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportOnInteract : MonoBehaviour
{
    public GameObject VisualTerm;

    public GameObject AudioTerm;

    public GameObject InfoTerm;

    private Vector3 originallocation;

    public LayerMask AudioTerminal;

    public LayerMask InfoTerminal;

    public LayerMask VisualTerminal;

    private bool lookingaudio;

    private bool lookinginfo;

    private bool lookingvisual;

    public GameObject interacticon;

    public bool usingterminal = false;

    Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {





        // AUDIO TERMINAL

        lookingaudio = Physics.Raycast(transform.position, Vector3.forward, AudioTerminal);

        if (lookingaudio)
        {
            interacticon.SetActive(true);
        }

        else
        {
            interacticon.SetActive(false);
        }

        if (lookingaudio & Input.GetKeyDown(KeyCode.E))
        {
            AudioTerm.SetActive(true);

        }


        // INFO TERMINAL

        lookinginfo = Physics.Raycast(transform.position, Vector3.forward, InfoTerminal);

        if (lookinginfo)
        {
            AudioTerm.SetActive(true);
        }

        else
        {
            interacticon.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
        }

        if (lookinginfo & Input.GetKeyDown(KeyCode.E))
        {
            InfoTerm.SetActive(true);
            Cursor.lockState = CursorLockMode.None;

        }


        // VISUAL TERMINAL

        lookingvisual = Physics.Raycast(transform.position, Vector3.forward, VisualTerminal);

        if (lookingvisual)
        {
            interacticon.SetActive(true);
        }

        else
        {
            interacticon.SetActive(false);
        }

        if (lookingvisual & Input.GetKeyDown(KeyCode.E))
        {
            VisualTerm.SetActive(true) ;
            Cursor.lockState = CursorLockMode.None;
        }

  

    }

 
}
