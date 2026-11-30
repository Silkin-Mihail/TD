using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Reference : MonoBehaviour
{
    private bool lookReference;
    [SerializeField] Transform locker;
    [SerializeField] Text reference;
    [SerializeField] Transform cover;
    private void Start()
    {
        lookReference = true;
    }
    public void Click()
    { 
        if (lookReference) 
        { 
            locker.gameObject.SetActive(false); 
            reference.transform.gameObject.SetActive(false);
            cover.gameObject.SetActive(false);
            lookReference = false;
        }
        else
        {
            locker.gameObject.SetActive(true);
            reference.transform.gameObject.SetActive(true);
            lookReference = true;
            cover.gameObject.SetActive(true);
        }
    }
}
