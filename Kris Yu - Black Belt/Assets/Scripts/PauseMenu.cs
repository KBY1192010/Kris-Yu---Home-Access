using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject PauseCanvas;

    void Start()
    {
        PauseCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PauseCanvas.activeSelf)
            {
                Time.timeScale = 1f;
                PauseCanvas.SetActive(false);
            }

            else
            {
                Time.timeScale = 0f;
                PauseCanvas.SetActive(true);
            }
        }
    }
}
