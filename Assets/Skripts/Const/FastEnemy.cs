using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastEnemy : Enemy
{
    void Start()
    {
        armor = 0;
        maxHp = 6;
        maxHPforWave = 2;
        speed = 2;
        EnemyStart();
    }
    private void Update()
    {
        UpdateEnemy();
    }
}
