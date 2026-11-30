using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class Bilding : MonoBehaviour
{
    [SerializeField] public float maxHp, tHp ,cost,damage;
    [SerializeField] protected Block TargetBlock;
    [SerializeField] protected TextMeshPro hpbar;
    public string tipBlockB;
    protected void SnapToBlock()
    {
        transform.position=TargetBlock.transform.position;
        TargetBlock.CloseBlock();
    }
    protected void Created()
    {
        SnapToBlock();
        tHp = maxHp;
        hpbar.text= tHp.ToString() + "/" +maxHp.ToString();
    }
    public void WaveStart()
    {
        tHp = maxHp;
        hpbar.text = tHp.ToString() + "/" + maxHp.ToString();
    }
    public void GetDamageTower(float damegeFor)
    {
        tHp = tHp - damegeFor;
        hpbar.text = tHp.ToString() + "/" + maxHp.ToString();
        if (tHp <= 0)
        {
            TargetBlock.UnLockBlock();
            Destroy(gameObject);
        }
    }
    protected void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            FindObjectOfType<KeeperInformation>().getTargetBlock("Bilding", TargetBlock,this);
        }
    }
}
