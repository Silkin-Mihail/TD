using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HardEnemy : Enemy
{
    void Start()
    {
        armor = 3;
        maxHp = 15;
        maxHPforWave = 4;
        speed = 0.8f;
        EnemyStart();
    }
    private void Update()
    {
        UpdateEnemy();
    }
}
