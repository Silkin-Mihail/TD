using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseBlock : Block
{
    Vector2Int gridPos;
    private void Start()
    {
        tipBlock = "ClosePoint";
        KI = FindObjectOfType<KeeperInformation>();
    }
}
