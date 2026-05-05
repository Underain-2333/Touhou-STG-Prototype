using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void SpawnEnemyEventHandler(EnemySpawnEventArgs _eventArgs);

public class EnemySpawnEventArgs : EventArgs
{
    public int SpawningPointIndex {  get; set; }

    public float SpawnCoolDown { get; set; }

    public int AmountOfSpawnedEnemy {  get; set; }  

    public int EnemyIndex {  get; set; }

    public Vector3 InputOfSpawnedEnemy {  get; set; }

}
