using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSell : MonoBehaviour
{
    [SerializeField] public Menu menu;
    protected void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            FindObjectOfType<KeeperInformation>().moneyUpDate(menu.SellBilding.cost/2);
            menu.SellBilding.GetDamageTower(menu.SellBilding.maxHp);
            menu.menuUpdate(0, menu.targetBlock, menu.tipBlock, null);
        }
    }
}
