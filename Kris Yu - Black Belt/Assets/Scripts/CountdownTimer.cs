using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    public float delay = 3f;
    public float messageFontSize = 200;
    private TMP_Text countdownText;

    void Start()
    {
        Time.timeScale = 0f;
        countdownText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (Time.unscaledDeltaTime > 0.1f) return;

        delay -= Time.unscaledDeltaTime;

        if (delay > 0f)
        {
            countdownText.text = Mathf.CeilToInt(delay).ToString();
        }
        else if (delay > -1.5f)
        {
            Time.timeScale = 1f;
            countdownText.fontSize = messageFontSize;
            countdownText.text = "THE LAVA IS RISING";
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
