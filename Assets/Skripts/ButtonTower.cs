using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonTower : MonoBehaviour
{
    [SerializeField] public Menu menu;
    [SerializeField] int nomer;
    [SerializeField] Transform range;
    bool lookRange;
    private void Start()
    {
        lookRange = false;
        range.gameObject.SetActive(false);
    }
    private void Update()
    {
        range.gameObject.SetActive(lookRange);
        lookRange = false;
    }
    protected void OnMouseOver()
    {
        lookRange=true;
        if (Input.GetMouseButtonDown(0))
        {
            FindObjectOfType<KeeperInformation>().targetBilding= FindObjectOfType<KeeperInformation>().Towers[nomer];
            if (menu.targetBlock.isNotClose)
            {
                if (FindObjectOfType<KeeperInformation>().CanBild(menu.tipBlock))
                {
                    Instantiate(FindObjectOfType<KeeperInformation>().targetBilding, menu.targetBlock.transform.position, Quaternion.identity);
                    menu.menuUpdate(0,menu.targetBlock,menu.tipBlock, null);
                    range.gameObject.SetActive(false);
                }
            }
        }
    }
}
