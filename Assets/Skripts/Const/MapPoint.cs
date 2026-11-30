using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapPoint : Block
{
    Vector2Int gridPos;
    private void Start()
    {
        tipBlock = "MapPoint";
        KI = FindObjectOfType<KeeperInformation>();
    }
}
