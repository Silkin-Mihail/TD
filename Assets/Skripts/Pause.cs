using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour
{
    private int mode;
    [SerializeField] public Transform locker;
    private void Start()
    {
        mode = 0;
        locker.gameObject.SetActive(false);
    }
    public void pause()
    {
        if (mode == 0)
        {
            mode = 1;
            Time.timeScale = 0;
            locker.gameObject.SetActive(true);
        }
        else
        {
            mode = 0;
            Time.timeScale = 1;
            locker.gameObject.SetActive(false);
        }
    }
}
