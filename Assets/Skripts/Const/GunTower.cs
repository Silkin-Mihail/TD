using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunTower : Tower
{
    void Start()
    {
        cost = 150f;
        maxHp = 10f;
        damage = 15f;
        attackTime = 4f;
        attackRadius = 5.5f;
        TowerStart();
    }
    void Update()
    {
        TowerUpdate();
    }
}
