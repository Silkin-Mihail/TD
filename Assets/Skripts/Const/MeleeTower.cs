using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeTower : Tower
{
    void Start()
    {
        cost = 75f;
        maxHp = 30f;
        damage = 10f;
        attackTime = 2.5f;
        attackRadius = 1.5f;
        TowerStart();
    }
    void Update()
    {
        TowerUpdate();
    }
}
