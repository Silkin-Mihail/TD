using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class Tower : Bilding
{
    protected float attackTime, KD, attackRadius,attackD;
    protected Enemy targetEnemy;
    protected bool canAttack = false, readyAttack = false;
    protected Transform towerTop, EnemyTop;
    [SerializeField]protected Animation An;
    protected void TowerStart()
    {
        var mapPoints = FindObjectsOfType<MapPoint>();
        foreach (var mapPoint in mapPoints)
        {
            if (mapPoint.name == (Mathf.RoundToInt(transform.position.x) + ";" + Mathf.RoundToInt(transform.position.z)))
            {
                TargetBlock = mapPoint;
            }
        }
        towerTop = transform.Find("TowerTop");
        Created();
    }

    protected void TowerUpdate()
    {
        CanAttack();
        if (targetEnemy != null)
        {
            towerTop.LookAt(EnemyTop);
        }
        if (!readyAttack)
        {
            kdAttack();
        }
        Attack();
    }
    protected void Attack()
    {
        if (readyAttack && canAttack)
        {
            An.an();
            targetEnemy.GetDamage(damage);
            readyAttack = false;
        }
    }
    protected void CanAttack()
    {
        targetEnemy=null;
        canAttack = false;
        var enemys = FindObjectsOfType<Enemy>();
        if (enemys.Length != 0)
        {
            attackD = attackRadius;
            foreach (Enemy enemy in enemys)
            {
                float distanceToEnemy = Vector3.Distance(enemy.transform.position, transform.position);
                if (distanceToEnemy<attackRadius)
                {
                    if (targetPrioritet(distanceToEnemy, attackD))
                    {
                        targetEnemy = enemy;
                        EnemyTop = targetEnemy.transform;
                        attackD = distanceToEnemy;
                        canAttack = true;
                    }
                }
            }
        }
    }
    protected void kdAttack()
    {
        if (readyAttack == false)
        {
            KD += Time.deltaTime;
        }
        if (attackTime < KD)
        {
            readyAttack = true;
            KD = 0;
        }
    }
    protected bool targetPrioritet(float newEnemy,float oldEnemy)
    {
        if (oldEnemy >= newEnemy) { return (true); }
        else { return (false); }
    }
}
