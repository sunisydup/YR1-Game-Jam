using UnityEngine;
using TMPro;
using System;

public class KeybindSwitch : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private TextMeshProUGUI buttonLbl;

    private void Start()
    {
        buttonLbl.text = PlayerPrefs.GetString("KeySwitch");
    }

    private void Update()
    {
        if (buttonLbl.text == "Awaiting Input")
        {
            foreach (KeyCode keycode in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKey(keycode))
                {
                    buttonLbl.text = keycode.ToString();
                    PlayerPrefs.SetString("KeySwitch", keycode.ToString());
                    PlayerPrefs.Save();
                }
            }
        }
    }

    public void ChangeKey()
    {
        buttonLbl.text = "Awaiting Input";
    }
}
