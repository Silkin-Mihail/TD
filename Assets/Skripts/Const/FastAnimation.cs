using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastAnimation : Animation
{
    [SerializeField] private float maxTime;
    [SerializeField] private Transform Shot1,Shot2;
    private bool goTime;
    private float lifeTime;
    void Start()
    {
        Shot1.gameObject.SetActive(false);
        Shot2.gameObject.SetActive(false);
        goTime = false;
        funtion = 0;
    }
    void Update()
    {
        if (funtion == 1 && goTime == false)
        {
            lifeTime = 0;
            Shot1.gameObject.SetActive(true);
            Shot2.gameObject.SetActive(true);
            goTime = true;
        }
        if (funtion == 1 && lifeTime >= maxTime)
        {
            Shot1.gameObject.SetActive(false);
            Shot2.gameObject.SetActive(false);
            funtion = 0;
            goTime = false;
        }
        lifeTime += Time.deltaTime;
    }
}