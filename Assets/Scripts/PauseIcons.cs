using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseIcons : MonoBehaviour
{

    public GameObject PauseCanvas;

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

    public void Loadmenu()
    {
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
}
