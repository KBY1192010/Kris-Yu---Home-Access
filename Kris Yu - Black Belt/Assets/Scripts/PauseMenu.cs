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
                Unpause();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        PauseCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Unpause()
    {
        PauseCanvas.SetActive(false);
        Time.timeScale = 1f;
    }
}
