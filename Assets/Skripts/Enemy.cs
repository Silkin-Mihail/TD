using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] public int DamegeLife;
    protected bool canDie; 
    protected PathFinder pathFinder;
    protected List<WayPoint> path;
    protected Vector3 oldPosition,newPosition;
    [SerializeField]protected float kof,maxHp,maxHPforWave, tHp,speed,armor;
    [SerializeField] protected TextMeshPro hpbar;
    public void EnemyStart()
    {
        canDie = true;
        tHp = maxHp+maxHPforWave * (FindObjectOfType<KeeperInformation>().wave-1) ;
        hpbar.text = tHp.ToString();
        pathFinder = gameObject.AddComponent<PathFinder>();
        path = pathFinder.GetPath();
        transform.LookAt(path[0].transform);
        StartCoroutine(MoveEnemy());
    }
    public void GetDamage(float damage)
    {
        if (damage > armor)
        {
            tHp = tHp - damage+armor;
            if (tHp <= 0 && canDie)
            {
                canDie=false;
                FindObjectOfType<KeeperInformation>().enemyDead(DamegeLife);
                Destroy(gameObject);
            }
        }
        hpbar.text = tHp.ToString();
    }
    IEnumerator MoveEnemy()
    {
        foreach (WayPoint wayPoint in path) {
            oldPosition=transform.position;
            newPosition=wayPoint.transform.position;
            transform.LookAt(wayPoint.transform);
            yield return new WaitForSeconds(1 / speed);
            transform.position=wayPoint.transform.position;
        }
        FindObjectOfType<KeeperInformation>().enemyIn(DamegeLife);
        Destroy(gameObject);
    }
    protected void UpdateEnemy()
    {
        kof = Vector3.Distance(transform.position, newPosition);
        transform.position = Vector3.Lerp(transform.position,newPosition,Time.deltaTime*speed/kof);
    }
}
