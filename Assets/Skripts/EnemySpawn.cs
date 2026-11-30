using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public Queue<Enemy> qeueu = new Queue<Enemy>();
    float spawnInterval=3f;
    protected PathFinder pathFinder;
    protected List<WayPoint> path;
    protected int EnemyPoints;
    [SerializeField] public List<Enemy> Enemys;
    protected int targetCost;
    protected Enemy targetEnemy;
    public void LevelStart()
    {
        EnemyPoints=5*FindObjectOfType<KeeperInformation>().wave;
        while (EnemyPoints > 0)
        {
            targetCost = UnityEngine.Random.Range(0, Enemys.Count);
            targetEnemy = Enemys[targetCost];
            if(EnemyPoints >=targetEnemy.DamegeLife)
            {
                EnemyPoints=EnemyPoints-targetEnemy.DamegeLife;
                qeueu.Enqueue(targetEnemy);
            }
        }
        StartCoroutine(EnemySpawning());
    }
    IEnumerator EnemySpawning()
    {
        while (qeueu.Count > 0) 
        {
            Instantiate(qeueu.Dequeue(), transform.position, Quaternion.identity);
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
