using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] public Transform Camera;
    private void Start()
    {
        Camera= FindObjectOfType<CameraMove>().transform;
    }
    void Update()
    {
        transform.LookAt(Camera);
    }
}

