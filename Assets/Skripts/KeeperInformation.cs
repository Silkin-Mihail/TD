using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class KeeperInformation : MonoBehaviour
{
    public int life, wave, enemyc;
    public float money;
    private Text moneyText, lifeText, waveText, defeatText;
    private UnityEngine.UI.Button WaveStart;
    [SerializeField] public List<Bilding> Towers;
    [SerializeField] public int EndLevel, Spawns;
    public Bilding targetBilding;
    [SerializeField] public Menu menu;
    [SerializeField] Transform StartLocker;
    public Block targetBlock;
     void Start()
    {
        life = 10;
        money = 150f;
        wave = 0;
        defeatText = GameObject.Find("defeat").GetComponent<Text>();
        WaveStart = GameObject.Find("waveStart").GetComponent<UnityEngine.UI.Button>();
        moneyText = GameObject.Find("money").GetComponent<Text>();
        lifeText = GameObject.Find("life").GetComponent<Text>();
        waveText = GameObject.Find("wave").GetComponent<Text>();
        waveText.gameObject.SetActive(false);
        defeatText.gameObject.SetActive(false);
        moneyText.text = Mathf.RoundToInt(money).ToString();
        lifeText.text=life.ToString();
        waveText.text = "Wave" +wave.ToString();
        targetBilding = Towers[0];
    }
    public void LevelStart()
    {
        wave ++;
        enemyc = wave*5*Spawns;
        WaveStart.gameObject.SetActive(false);
        StartLocker.gameObject.SetActive(false);
        waveText.gameObject.SetActive(true);
        waveText.text ="Волна "+ wave.ToString();
        var bildings =FindObjectsOfType<Bilding>();
        foreach (var bilding in bildings)
        {
            bilding.WaveStart();
        }
        var Enemy = FindObjectsOfType<EnemySpawn>();
        foreach (var enemy in Enemy)
        {
            enemy.LevelStart();
        }
    }
    public void enemyDead(float reward)
    {
        moneyUpDate(reward*10);
        enemyc=enemyc- Mathf.RoundToInt(reward);
        FindEnemy();
    }
    public void enemyIn(int damegee)
    {
        life=life-damegee;
        enemyc = enemyc - Mathf.RoundToInt(damegee);
        damegee = 0;
        if (life <= 0) { StartCoroutine(defeat()); }
        lifeText.text = life.ToString();
        FindEnemy();
    }
    private void FindEnemy() 
    {
        if ( enemyc <= 0)
        {
            if (wave == EndLevel )
            {
                defeatText.gameObject.SetActive(true);
                defeatText.text = "Победа";
                StartCoroutine(defeat());
            }
            else
            {
                moneyUpDate(100f);
                LevelStart();
            }
        }
    }
    IEnumerator defeat()
    {
        defeatText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(0);
    }
    public void getBilding(int nomber)
    {
        targetBilding = Towers[nomber];
    }
    public bool CanBild(string tipBlock)
    {
        if (money >= targetBilding.cost)
        {
            if (tipBlock == targetBilding.tipBlockB) {
                moneyUpDate(-targetBilding.cost);
                return true; }
            else { return false; }
        }
        else { return false; }
    }
    public void getTargetBlock(string tipBlock,Block block,Bilding bilding)
    {
        targetBlock = block;
        switch (tipBlock) 
        {
            case "MapPoint":
                if (targetBlock.isNotClose)
                {
                    menu.menuUpdate(1, targetBlock,tipBlock,null);
                }
                else
                {
                    menu.menuUpdate(2, targetBlock,tipBlock,bilding);
                }
                break;                
            case "ClosePoint":
                menu.menuUpdate(3, targetBlock, tipBlock,null);
                break;
            case "Bilding":
                menu.menuUpdate(2, targetBlock, tipBlock, bilding);
                break;
            default:
                menu.menuUpdate(0, targetBlock, tipBlock, bilding);
                break;
        }
    }
    public void moneyUpDate(float delta)
    {
        money =money+ delta;
        moneyText.text = Mathf.RoundToInt(money).ToString();
    }
}
