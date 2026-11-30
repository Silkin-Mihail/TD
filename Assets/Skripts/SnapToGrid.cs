using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class SnapToGrid : MonoBehaviour
{
    void Update()
    {
        Vector3 NewPosition;
        NewPosition.x=Mathf.RoundToInt(transform.position.x)*1f;//округление вектора по х
        NewPosition.z = Mathf.RoundToInt(transform.position.z) * 1f;//округление вектора по z
        NewPosition.y = 0;//приравнивание вектора по y к 0
        transform.position = NewPosition;//приравнивание позиции к вектору
        string BlockName =NewPosition.x+";"+NewPosition.z;
        gameObject.name = BlockName;//меняет имя блока 
    }
}
