using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackEnemy : Enemy
{
    protected float attackTime, KD, attackRadius, attackD,damageEnemy;
    [SerializeField]protected Bilding targetBilding;
    protected bool canAttack = false, readyAttack = false;
    [SerializeField] protected Transform weapon;
    [SerializeField] protected Animation An;
    void Start()
    {
        armor = 2;
        maxHp = 10;
        maxHPforWave = 3;
        speed = 0.7f;
        EnemyStart();
        weapon = transform.Find("Weapon");
        damageEnemy = 5;
        attackTime = 1f;
        attackRadius = 3.5f;
    }
    void Update()
    {
        UpdateEnemy();
        CanAttack();
        if (targetBilding != null)
        {
            weapon.LookAt(targetBilding.transform);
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
            targetBilding.GetDamageTower(damageEnemy);
            readyAttack = false;
        }
    }
    protected void CanAttack()
    {
        targetBilding = null;
        canAttack = false;
        var Bilding = FindObjectsOfType<Bilding>();
        if (Bilding.Length != 0)
        {
            attackD = attackRadius;
            foreach (Bilding bilding in Bilding)
            {
                float distanceToEnemy = Vector3.Distance(bilding.transform.position, transform.position);
                if (distanceToEnemy < attackRadius)
                {
                    if (targetPrioritet(distanceToEnemy, attackD))
                    {
                        targetBilding = bilding;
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
    protected bool targetPrioritet(float newEnemy, float oldEnemy)
    {
        if (oldEnemy >= newEnemy) { return (true); }
        else { return (false); }
    }
}
