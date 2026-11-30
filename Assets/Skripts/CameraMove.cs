using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private int xmax, xmin, zmax, zmin;
    private Vector3 pos;
    private void Update()
    {
        pos = transform.position;
        if (Input.GetKey(KeyCode.A))
        {
            if (pos.x + Time.deltaTime*3  > xmax)
            {
                transform.position = new Vector3(xmax, transform.position.y, transform.position.z);
            }
            else
            {
                transform.position = new Vector3(transform.position.x + Time.deltaTime*3 , transform.position.y, transform.position.z);
            }
        }
        if (Input.GetKey(KeyCode.D))
        {
            if (pos.x - Time.deltaTime*3  < xmin)
            {
                transform.position = new Vector3(xmin, transform.position.y, transform.position.z);
            }
            else
            {
                transform.position = new Vector3(transform.position.x - Time.deltaTime * 3 , transform.position.y, transform.position.z);
            }
        }
        if (Input.GetKey(KeyCode.W))
        {
            if (pos.z - Time.deltaTime * 3  < zmin)
            {
                transform.position = new Vector3(transform.position.x,transform.position.y,zmin);
            }
            else
            {
                transform.position = new Vector3(transform.position.x, transform.position.y , transform.position.z - Time.deltaTime * 3 );
            }
        }
        if (Input.GetKey(KeyCode.S))
        {
            if (pos.z + Time.deltaTime * 3  > zmax)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y, zmax);
            }
            else
            {
                transform.position = new Vector3(transform.position.x, transform.position.y , transform.position.z + Time.deltaTime * 3 );
            }
        }
    }
}
