using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Block : MonoBehaviour
{
    protected string tipBlock;
    public bool isNotClose =true;
    public KeeperInformation KI;
    public void CloseBlock() 
    {
        isNotClose = false;
    }
    public void UnLockBlock()
    {
        isNotClose = true;
    }
    public bool isClose()
    {
        return isNotClose;
    }
    public Vector2Int GetGridPos()
    {
        return new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
            );
    }
    public string GetTypeBlock()
    {
        return (tipBlock);
    }
    protected void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            KI.getTargetBlock(tipBlock,this,null);
        }
    }
    public void del()
    {
        Destroy(gameObject);
    }
}
