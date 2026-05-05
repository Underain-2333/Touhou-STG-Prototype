using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawning_Controller : MonoBehaviour
{
    [SerializeField] private GameObject BossUI;

    [SerializeField] private GameObject Boss;

    public List<AudioClip> BGMs;

    private void Start()
    {
        BossUI.SetActive(false);
        Boss.SetActive(false);

        StartCoroutine(SpawningEnemyTimer());
    }

    IEnumerator SpawningEnemyTimer()//敌人生成时间轴↓
    {
        //***************Intro***************//

        yield return new WaitForSeconds(3f);

        SetEventArgs(13, 0, 1, 2, new Vector3(0, -1, 0));

        yield return new WaitForSeconds(1.5f);

        SetEventArgs(12, 0, 1, 2, new Vector3(0, -1, 0));

        yield return new WaitForSeconds(1f);

        SetEventArgs(6, 1f, 4, 3, new Vector3(1, 0, 0));
        SetEventArgs(8, 1f, 4, 3, new Vector3(-1, 0, 0));

        //************************************//

        yield return new WaitForSeconds(12f);

        if (PlayAudio_EventBus.Instance != null)
        {
            PlayAudio_EventBus.Instance.NotifyPlayBGM(0);
        }
        //播放BGM

        yield return new WaitForSeconds(3f);

        //****************Start_01*******************//

        SetEventArgs(13, 1f, 28, 3, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(1.5f);
        SetEventArgs(1, 3f, 8, 0, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(2f);
        SetEventArgs(5, 2f, 8, 0, new Vector3(1, -0.7f, 0));

        yield return new WaitForSeconds(25f);

        SetEventArgs(12, 1f, 28, 3, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(1.5f);
        SetEventArgs(1, 3f, 8, 0, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(2f);
        SetEventArgs(4, 2f, 8, 0, new Vector3(-1, -0.7f, 0));

        //******************************************//

        yield return new WaitForSeconds(28f);

        //****************Start_02 * ******************//

        SetEventArgs(12, 2, 9, 1, new Vector3(-0.7f, -1, 0));
        yield return new WaitForSeconds(3f);
        SetEventArgs(6, 0.4f, 40, 3, new Vector3(1.5f, 0, 0));
        yield return new WaitForSeconds(10f);
        SetEventArgs(3, 0, 1, 7, new Vector3(0, -1, 0));

        yield return new WaitForSeconds(10f);

        SetEventArgs(13, 2, 9, 1, new Vector3(0.7f, -1, 0));
        yield return new WaitForSeconds(3f);
        SetEventArgs(7, 0.4f, 40, 3, new Vector3(-1.5f, 0, 0));
        yield return new WaitForSeconds(10f);
        SetEventArgs(2, 0, 1, 7, new Vector3(0, -1, 0));

        //******************************************//

        yield return new WaitForSeconds(11f);

        //****************Start_03*******************//

        SetEventArgs(7, 0.7f, 20, 3, new Vector3(-1, 0, 0));
        yield return new WaitForSeconds(1.3f);
        SetEventArgs(9, 0.7f, 20, 3, new Vector3(1, 0, 0));
        yield return new WaitForSeconds(5f);
        SetEventArgs(13, 0, 1, 4, new Vector3(0, -1, 0));

        yield return new WaitForSeconds(13f);

        SetEventArgs(9, 0.7f, 20, 3, new Vector3(1, 0, 0));
        yield return new WaitForSeconds(1.3f);
        SetEventArgs(7, 0.7f, 20, 3, new Vector3(-1, 0, 0));
        yield return new WaitForSeconds(5f);
        SetEventArgs(12, 0, 1, 4, new Vector3(0, -1, 0));

        //******************************************//

        yield return new WaitForSeconds(16f);

        //****************Start_04*******************//

        SetEventArgs(13, 0, 1, 7, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(3, 0, 1, 7, new Vector3(0, -1.15f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(1, 0, 1, 7, new Vector3(0, -1.3f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(2, 0, 1, 7, new Vector3(0, -1.45f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(12, 0, 1, 7, new Vector3(0, -1.6f, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(12, 0, 1, 7, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(2, 0, 1, 7, new Vector3(0, -1.15f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(1, 0, 1, 7, new Vector3(0, -1.3f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(3, 0, 1, 7, new Vector3(0, -1.45f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(13, 0, 1, 7, new Vector3(0, -1.6f, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(11, 0, 1, 7, new Vector3(-3.5f, 1.3f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-3.1f, 1.2f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-2.7f, 1.1f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-2.3f, 1, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-1.9f, 0.9f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-1.5f, 0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-1.1f, 0.7f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-0.7f, 0.6f, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(10, 0, 1, 7, new Vector3(3.5f, 1.3f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(3.1f, 1.2f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(2.7f, 1.1f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(2.3f, 1, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(1.9f, 0.9f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(1.5f, 0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(1.1f, 0.7f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(0.7f, 0.6f, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(1, 0, 1, 7, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(2, 0, 1, 7, new Vector3(0, -1.3f, 0));
        SetEventArgs(3, 0, 1, 7, new Vector3(0, -1.3f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(13, 0, 1, 7, new Vector3(0, -1.6f, 0));
        SetEventArgs(12, 0, 1, 7, new Vector3(0, -1.6f, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(10, 0, 1, 7, new Vector3(0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(9, 0, 1, 7, new Vector3(0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(6, 0, 1, 7, new Vector3(0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(5, 0, 1, 7, new Vector3(0.8f, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(13, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(3, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(1, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(2, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(12, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(4, 0, 1, 7, new Vector3(-0.8f, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(7, 0, 1, 7, new Vector3(-0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(8, 0, 1, 7, new Vector3(-0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(11, 0, 1, 7, new Vector3(-0.8f, 0, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(1, 0, 1, 7, new Vector3(0, -1.6f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(2, 0, 1, 7, new Vector3(0, -1.3f, 0));
        SetEventArgs(3, 0, 1, 7, new Vector3(0, -1.3f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(13, 0, 1, 7, new Vector3(0, -1f, 0));
        SetEventArgs(12, 0, 1, 7, new Vector3(0, -1f, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(11, 0, 1, 7, new Vector3(-0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(8, 0, 1, 7, new Vector3(-0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(7, 0, 1, 7, new Vector3(-0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(4, 0, 1, 7, new Vector3(-0.8f, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(12, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(2, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(1, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(3, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(13, 0, 1, 7, new Vector3(0, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(5, 0, 1, 7, new Vector3(0.8f, -0.8f, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(6, 0, 1, 7, new Vector3(0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(9, 0, 1, 7, new Vector3(0.8f, 0, 0));
        yield return new WaitForSeconds(0.15f);
        SetEventArgs(10, 0, 1, 7, new Vector3(0.8f, 0, 0));

        yield return new WaitForSeconds(4f);

        SetEventArgs(10, 0, 1, 7, new Vector3(3.5f, 1.3f, 0));
        SetEventArgs(11, 0, 1, 7, new Vector3(-3.5f, 1.3f, 0));
        yield return new WaitForSeconds(0.3f);
        SetEventArgs(10, 0, 1, 7, new Vector3(3.1f, 1.2f, 0));
        SetEventArgs(11, 0, 1, 7, new Vector3(-3.1f, 1.2f, 0));
        yield return new WaitForSeconds(0.3f);
        SetEventArgs(10, 0, 1, 7, new Vector3(2.7f, 1.1f, 0));
        SetEventArgs(11, 0, 1, 7, new Vector3(-2.7f, 1.1f, 0));
        yield return new WaitForSeconds(0.3f);
        SetEventArgs(10, 0, 1, 7, new Vector3(2.3f, 1, 0));
        SetEventArgs(10, 0, 1, 7, new Vector3(-2.3f, 1, 0));
        yield return new WaitForSeconds(0.3f);
        SetEventArgs(10, 0, 1, 7, new Vector3(1.9f, 0.9f, 0));
        SetEventArgs(11, 0, 1, 7, new Vector3(-1.9f, 0.9f, 0));
        yield return new WaitForSeconds(0.3f);
        SetEventArgs(10, 0, 1, 7, new Vector3(1.5f, 0.8f, 0));
        SetEventArgs(11, 0, 1, 7, new Vector3(-1.5f, 0.8f, 0));
        yield return new WaitForSeconds(0.3f);
        SetEventArgs(10, 0, 1, 7, new Vector3(1.1f, 0.7f, 0));
        SetEventArgs(11, 0, 1, 7, new Vector3(-1.1f, 0.7f, 0));
        yield return new WaitForSeconds(0.3f);
        SetEventArgs(10, 0, 1, 7, new Vector3(0.7f, 0.6f, 0));
        SetEventArgs(11, 0, 1, 7, new Vector3(-0.7f, 0.6f, 0));

        //******************************************//

        yield return new WaitForSeconds(5f);

        //****************Start_05 * ******************//

        SetEventArgs(13, 0.5f, 50, 3, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(3f);
        SetEventArgs(7, 3f, 7, 0, new Vector3(-1, 0, 0));
        yield return new WaitForSeconds(1f);
        SetEventArgs(12, 8, 3, 4, new Vector3(0, -1.5f, 0));
        yield return new WaitForSeconds(2f);
        SetEventArgs(1, 8, 3, 4, new Vector3(0, -1f, 0));

        yield return new WaitForSeconds(22);

        SetEventArgs(12, 0.5f, 50, 3, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(3f);
        SetEventArgs(6, 3f, 7, 0, new Vector3(1, 0, 0));
        yield return new WaitForSeconds(1f);
        SetEventArgs(13, 8, 3, 4, new Vector3(0, -1.5f, 0));
        yield return new WaitForSeconds(2f);
        SetEventArgs(1, 8, 3, 4, new Vector3(0, -1f, 0));

        //******************************************//

        yield return new WaitForSeconds(24);

        //****************Start_06*******************//

        SetEventArgs(1, 10f, 1, 5, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(5f);
        SetEventArgs(13, 12f, 2, 5, new Vector3(0, -1, 0));
        SetEventArgs(12, 12f, 2, 5, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(28f);
        SetEventArgs(3, 0, 1, 5, new Vector3(0, -1, 0));
        SetEventArgs(2, 0, 1, 5, new Vector3(0, -1, 0));

        //******************************************//

        yield return new WaitForSeconds(16f);

        //****************Start_07*******************//

        SetEventArgs(10, 0, 1, 6, new Vector3(1, 0.3f, 0));
        yield return new WaitForSeconds(2f);
        SetEventArgs(11, 0, 1, 6, new Vector3(-1, 0.3f, 0));

        yield return new WaitForSeconds(12f);

        SetEventArgs(1, 0, 1, 6, new Vector3(0, -1f, 0));
        yield return new WaitForSeconds(1f);
        SetEventArgs(13, 0, 1, 6, new Vector3(0, -1.3f, 0));
        SetEventArgs(12, 0, 1, 6, new Vector3(0, -1.3f, 0));

        yield return new WaitForSeconds(14f);

        SetEventArgs(10, 0, 1, 6, new Vector3(0.5f, 0.2f, 0));
        yield return new WaitForSeconds(0.25f);
        SetEventArgs(10, 0, 1, 6, new Vector3(1f, 0.4f, 0));
        yield return new WaitForSeconds(0.25f);
        SetEventArgs(10, 0, 1, 6, new Vector3(1.5f, 0.8f, 0));

        yield return new WaitForSeconds(17f);

        SetEventArgs(11, 0, 1, 6, new Vector3(-0.5f, 0.2f, 0));
        yield return new WaitForSeconds(0.25f);
        SetEventArgs(11, 0, 1, 6, new Vector3(-1f, 0.4f, 0));
        yield return new WaitForSeconds(0.25f);
        SetEventArgs(11, 0, 1, 6, new Vector3(-1.5f, 0.8f, 0));

        //******************************************//

        yield return new WaitForSeconds(15f);

        //****************Start_07*******************//

        SetEventArgs(1, 0, 1, 2, new Vector3(0, -1, 0));

        yield return new WaitForSeconds(8f);

        SetEventArgs(13, 0, 1, 2, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(1f);
        SetEventArgs(12, 0, 1, 2, new Vector3(0, -1, 0));

        yield return new WaitForSeconds(10f);

        SetEventArgs(13, 0, 1, 2, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(0.5f);
        SetEventArgs(1, 0, 1, 2, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(0.5f);
        SetEventArgs(12, 0, 1, 2, new Vector3(0, -1, 0));

        yield return new WaitForSeconds(10f);

        SetEventArgs(12, 0, 1, 2, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(0.5f);
        SetEventArgs(1, 0, 1, 2, new Vector3(0, -1, 0));
        yield return new WaitForSeconds(0.5f);
        SetEventArgs(13, 0, 1, 2, new Vector3(0, -1, 0));

        //******************************************//

        yield return new WaitForSeconds(13f);

        if (PlayAudio_EventBus.Instance != null)
        {
            PlayAudio_EventBus.Instance.NotifyAudioAllStop();
        }//停止所有BGM

        yield return new WaitForSeconds(4f);

        if (PlayAudio_EventBus.Instance != null)
        {
            PlayAudio_EventBus.Instance.NotifyPlayBGM(1);
        }
        //播放BGM

        //****************Boss战*******************//

        Boss.SetActive(true);
        BossUI.SetActive(true);

        yield break;
        //*****************************************//
    }

    private static void SetEventArgs(int _spawningPointIndex, float _spawnCoolDown, int _amount, int _enemyIndex, Vector3 _enemyInput)
    {
        EnemySpawnEventArgs _eventArgs = new EnemySpawnEventArgs();

        _eventArgs.SpawningPointIndex = _spawningPointIndex;

        _eventArgs.SpawnCoolDown = _spawnCoolDown;

        _eventArgs.AmountOfSpawnedEnemy = _amount;

        _eventArgs.EnemyIndex = _enemyIndex;

        _eventArgs.InputOfSpawnedEnemy = _enemyInput;

        Event_Bus.Instance.NotifyEnemySpawn(_eventArgs);
    }
}
