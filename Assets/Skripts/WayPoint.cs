using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPoint : Block
{
    public WayPoint exploredFrom;
    [SerializeField] public bool isEnd= false;
    Vector2Int gridPos;
    private void Start()
    {
        tipBlock = "WayPoint";
        KI = FindObjectOfType<KeeperInformation>();
    }
    public bool GetBool()
    {
        return isEnd;
    }
}
