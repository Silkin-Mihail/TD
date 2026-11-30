using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public Block targetBlock;
    public string tipBlock;
    public Bilding SellBilding;
    [SerializeField] public Transform Sell, Clear, tower1, tower2, tower3, tower4,target;
    private void Start()
    {
        Sell.gameObject.SetActive(false);
        Clear.gameObject.SetActive(false);
        tower1.gameObject.SetActive(false);
        tower2.gameObject.SetActive(false);
        tower3.gameObject.SetActive(false);
        tower4.gameObject.SetActive(false);
        target.gameObject.SetActive(false);
    }
    public void menuUpdate(int mode,Block block,string tip,Bilding bilding)
    {
        targetBlock = block;
        tipBlock = tip;
        transform.position=targetBlock.transform.position;
        if(bilding != null) { SellBilding= bilding; }
        switch(mode)
        {
            case 0:
                Sell.gameObject.SetActive(false);
                Clear.gameObject.SetActive(false);
                tower1.gameObject.SetActive(false);
                tower2.gameObject.SetActive(false);
                tower3.gameObject.SetActive(false);
                tower4.gameObject.SetActive(false);
                target.gameObject.SetActive(false);
            break;
            case 1:
                Sell.gameObject.SetActive(false);
                Clear.gameObject.SetActive(false);
                tower1.gameObject.SetActive(true);
                tower2.gameObject.SetActive(true);
                tower3.gameObject.SetActive(true);
                tower4.gameObject.SetActive(true);
                target.gameObject.SetActive(true);
                break;
            case 2:
                Sell.gameObject.SetActive(true);
                Clear.gameObject.SetActive(false);
                tower1.gameObject.SetActive(false);
                tower2.gameObject.SetActive(false);
                tower3.gameObject.SetActive(false);
                tower4.gameObject.SetActive(false);
                target.gameObject.SetActive(true);
                break;
            case 3:
                Sell.gameObject.SetActive(false);
                Clear.gameObject.SetActive(true);
                tower1.gameObject.SetActive(false);
                tower2.gameObject.SetActive(false);
                tower3.gameObject.SetActive(false);
                tower4.gameObject.SetActive(false);
                target.gameObject.SetActive(true);
                break;
        }
    }
}
