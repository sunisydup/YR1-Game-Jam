using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseIcons : MonoBehaviour
{
    public GameObject VisualTerm;

    public GameObject AudioTerm;

    public GameObject InfoTerm;

    public GameObject PauseCanvas;

    public GameObject MainMenuCanvas;

    public GameObject ControlCanvas;

    public bool paused = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!paused & Input.GetKeyDown(KeyCode.Escape))
        {
            PauseCanvas.SetActive(true);
            paused = true;
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
        }

        else
            if (paused & Input.GetKeyDown(KeyCode.Escape))
        {
            PauseCanvas.SetActive(false);
            paused = false;
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
        }
        
    }

    public void controlmenu()
    {
        MainMenuCanvas.SetActive(false);
        ControlCanvas.SetActive(true);
    }

    public void mainmenufromcontrol()
    {
        ControlCanvas.SetActive(false);
        MainMenuCanvas.SetActive(true );
    }

    public void Loadmenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void resumebutton()
    {
        if (paused)
        {
            PauseCanvas.SetActive(false);
            paused = false;
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    public void backaudio()
    {
        AudioTerm.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void backvisual()
    {
        VisualTerm.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void backinfo()
    {
        InfoTerm.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }
}
