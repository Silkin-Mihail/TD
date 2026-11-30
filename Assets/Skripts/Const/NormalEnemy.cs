using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalEnemy : Enemy
{
    void Start()
    {
        armor = 1;
        maxHp = 10;
        maxHPforWave = 3;
        speed = 1;
        EnemyStart();
    }
    private void Update()
    {
        UpdateEnemy();
    }
}
