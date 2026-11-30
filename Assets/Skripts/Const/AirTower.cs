using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirTower :Tower
{
    void Start()
    {
        cost = 50f;
        maxHp = 10f;
        damage = 7f;
        attackTime = 1.5f;
        attackRadius = 3.5f;
        TowerStart();
    }
    void Update()
    {
        TowerUpdate();
    }
}
