using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public bool launchAtStart;
    public int actuallevel;
    public GameObject item1, item2, item3, item4, item5;
    public GameObject collectible1, collectible2;
    public List<GameObject> allItems;
    
    void Start()
    {
        actuallevel = 0;
        if (launchAtStart) SingletonMaster.levelEnded = true;
        StartCoroutine(DeroulementDesNiveaux());
    }
    public IEnumerator DeroulementDesNiveaux()
    {
        yield return new WaitForSeconds(0.4f);
    re:
        while (!SingletonMaster.levelEnded)
        {
            yield return null;
        }
        SingletonMaster.levelEnded = false;
        StartCoroutine(DeleteAllStill());
        yield return new WaitUntil(() => allDestroyed);
        actuallevel++;
        allDestroyed = false;
        StartCoroutine(LanceLevel(actuallevel));
        StartCoroutine(AttentCompletionLevel());
        goto re;
    }

    public IEnumerator LanceLevel(int quelNiveau)
    {
        switch (quelNiveau)
        {
            case 1:
                for (int i = 0; i < 100; i++) // Les serpentins
                {
                    if (i % 10 == 0)
                    {
                        InvoqueItem(4);
                        SingletonMaster.collectibleLeft++;
                        yield return new WaitForSeconds(0.1f);
                    }
                    else
                    {
                        InvoqueItem(6);
                        yield return new WaitForSeconds(0.05f);
                    }
                }
                break;
            case 2:
                for (int i = 0; i < 50; i++) // Les sourires
                {
                    if (i % 5 == 0)
                    {
                        InvoqueItem(4);
                        SingletonMaster.collectibleLeft++;
                        yield return new WaitForSeconds(0.1f);
                    }
                    else
                    {
                        InvoqueItem(1);
                        yield return new WaitForSeconds(0.1f);
                    }
                }
                break;
            case 3:
                for (int i = 0; i < 80; i++) // mix 3 et 6
                {
                    if (i % 8 == 0)
                    {
                        InvoqueItem(4);
                        SingletonMaster.collectibleLeft++;
                        yield return new WaitForSeconds(0.05f);
                    }
                    else
                    {
                        if (Random.Range(0,2) != 0)
                        {
                            InvoqueItem(3);
                        }
                        else
                        {
                            InvoqueItem(6);
                        }
                        yield return new WaitForSeconds(0.05f);
                    }
                }
                break;
            case 4:
                for (int i = 0; i < 600; i++) // Les bouboules
                {
                    if (i % 60 == 0)
                    {
                        InvoqueItem(4);
                        SingletonMaster.collectibleLeft++;
                        yield return new WaitForSeconds(0.05f);
                    }
                    else
                    {
                        InvoqueItem(7);
                        yield return new WaitForSeconds(0.005f);
                    }
                }
                break;

            case 5:
                for (int i = 0; i < 70; i++) //++ un mix difficile
                {
                    if (i % 7 == 0)
                    {
                        InvoqueItem(4); //

                        SingletonMaster.collectibleLeft ++;
                        yield return new WaitForSeconds(0.1f);
                    }
                    else
                    {
                        
                        // 1 2 3 6 ou 7
                        if (Random.Range(0, 3) == 0)
                        {
                            // 2 chance sur 3 de faire classiques 
                            InvoqueItem(Random.Range(0, 4));
                        }
                        else
                        {
                            InvoqueItem(Random.Range(6, 8));
                        }
                        yield return new WaitForSeconds(0.1f);
                    }
                }
                break;
        }
    }

    public IEnumerator AttentCompletionLevel()
    {
        while (SingletonMaster.collectibleLeft > 0)
        {
            yield return null;
        }
        SingletonMaster.levelEnded = true;
    }

    public void InvoqueItem(int quelItem)
    {
        switch (quelItem)
        {
            case 1: GameObject obj1 = Instantiate(item1, ReturnRandomSpawn(), Quaternion.identity); allItems.Add(obj1); break;
            case 2: GameObject obj2 = Instantiate(item2, ReturnRandomSpawn(), Quaternion.identity); allItems.Add(obj2); break;
            case 3: GameObject obj3 = Instantiate(item3, ReturnRandomSpawn(), Quaternion.identity); allItems.Add(obj3); break;
            case 4: GameObject obj4 = Instantiate(collectible1, ReturnRandomSpawn(), Quaternion.identity); allItems.Add(obj4); break;
            case 5: GameObject obj5 = Instantiate(collectible2, ReturnRandomSpawn(), Quaternion.identity); allItems.Add(obj5); break;
            case 6: GameObject obj6 = Instantiate(item4, ReturnRandomSpawn(), Quaternion.identity); allItems.Add(obj6); break;
            case 7: GameObject obj7 = Instantiate(item5, ReturnRandomSpawn(), Quaternion.identity); allItems.Add(obj7); break;
        }
    }
    public Vector3 ReturnRandomSpawn()
    {
        return new Vector2(Random.Range(-0.3f, 8.1f), Random.Range(10, 12));
    }

    public bool allDestroyed;
    public IEnumerator DeleteAllStill()
    {
        foreach (GameObject item in allItems)
        {
            if (item != null)
            {
                Destroy(item);
                yield return null;
            }
        }
        allDestroyed = true;
    }
}
