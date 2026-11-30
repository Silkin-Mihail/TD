using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ButtonClear : MonoBehaviour
{
    [SerializeField] public Menu menu;
    [SerializeField] public Block original;
    protected void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (FindObjectOfType<KeeperInformation>().money>=100)
            {
                FindObjectOfType<KeeperInformation>().moneyUpDate(-100f);
                Instantiate(original, menu.targetBlock.transform.position, Quaternion.identity);
                menu.menuUpdate(0, menu.targetBlock, menu.tipBlock, null);
                menu.targetBlock.del();
            }
        }
    }
}
