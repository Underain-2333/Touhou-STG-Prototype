using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class EnemySpawning_Point : MonoBehaviour
{
    public Enemy_ObjectPool EnemyObjectPool;

    public int SpawningPointIndex;

    public GameObject[] Enemys;

    private void Start()
    {
        Event_Bus.OnEnemySpawn += this.StartSpawningEnemyCoroutine;

        EnemyObjectPool = GameObject.FindGameObjectWithTag("EnemyObjectPool").GetComponent<Enemy_ObjectPool>();
    }

    private void OnDisable()
    {
        Event_Bus.OnEnemySpawn -= this.StartSpawningEnemyCoroutine;
    }

    //************生成敌人，此方法订阅着由EnemySpawn_Controller发布的全局通知************//

    private void StartSpawningEnemyCoroutine(EnemySpawnEventArgs _eventArgs)
    {
        if (_eventArgs.SpawningPointIndex == this.SpawningPointIndex)
        {
            StartCoroutine(SpawnEnemy(_eventArgs));
        }
    }



    IEnumerator SpawnEnemy(EnemySpawnEventArgs _eventArgs)
    {
        if (_eventArgs.AmountOfSpawnedEnemy <= 0)
        {
            yield break;
        }

        GameObject _newEnemy = EnemyObjectPool.CreateEnemy(Enemys[_eventArgs.EnemyIndex].gameObject, this.transform);
              
        _newEnemy.GetComponent<Enemy>().SetEnemyInput(_eventArgs.InputOfSpawnedEnemy);

        _newEnemy.GetComponent<Enemy>().EnemyObjectPool = this.EnemyObjectPool;
        
        yield return new WaitForSeconds(_eventArgs.SpawnCoolDown);

        _eventArgs.AmountOfSpawnedEnemy--;

        yield return SpawnEnemy(_eventArgs);
    }

    //******************************************************************************//
}
