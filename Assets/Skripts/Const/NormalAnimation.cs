using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalAnimation : Animation
{
    [SerializeField] private float maxTime;
    [SerializeField] private Transform Shot;
    private bool goTime;
    private float lifeTime;
    void Start()
    {
        Shot.gameObject.SetActive(false);
        goTime = false;
        funtion = 0;
    }
    void Update()
    {
        if (funtion == 1 && goTime==false)
        {
            lifeTime = 0;
            Shot.gameObject.SetActive(true);
            goTime = true;
        }
        if (funtion == 1 && lifeTime >= maxTime)
        {
            Shot.gameObject.SetActive(false);
            funtion = 0;
            goTime = false;
        }
        lifeTime += Time.deltaTime;
    }
}