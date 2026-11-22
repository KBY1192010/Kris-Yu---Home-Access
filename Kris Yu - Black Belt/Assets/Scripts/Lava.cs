using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaRising : MonoBehaviour
{
    public float riseSpeed = 5;
    
    private void Update()
    {
        transform.localScale += new Vector3(0, riseSpeed * Time.deltaTime, 0);
    }
}

