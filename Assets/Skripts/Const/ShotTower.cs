using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotTower : Tower
{
    void Start()
    {
        cost = 75f;
        maxHp = 15f;
        damage = 4f;
        attackTime = 0.5f;
        attackRadius = 2.5f;
        TowerStart();
    }
    void Update()
    {
        TowerUpdate();
    }
}
