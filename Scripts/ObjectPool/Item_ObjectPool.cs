using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item_ObjectPool : MonoBehaviour
{
    private Dictionary<int, Queue<GameObject>> m_Pool = new Dictionary<int, Queue<GameObject>>();//字典对象池

    private Dictionary<int, float> lastReturnTimes = new Dictionary<int, float>();//标记返回对象池的最后时间

    private Dictionary<GameObject, int> m_OutObjs = new Dictionary<GameObject, int>();//标记离开对象池的物体

    public float MaxIdleTime = 10f;//物体在对象池中的最大闲置时间
    public int MaxCapacity = 500;

    private void Start()
    {
        StartCoroutine(CheckShrink());
    }


    public GameObject CreateItem(GameObject _enemy, Vector3 _spawnPosition)
    {
        int _id = _enemy.GetInstanceID();

        GameObject _go = GetFromPool(_id);

        if (_go == null)
        {
            _go = Instantiate(_enemy, _spawnPosition, Quaternion.identity);
            if (!m_Pool.ContainsKey(_id))
            {
                m_Pool.Add(_id, new Queue<GameObject>());
            }
        }
        _go.transform.position = _spawnPosition;
        m_OutObjs.Add(_go, _id);
        return _go;
    }//创建物体

    public void Destroy(GameObject _go)
    {
        if (!m_OutObjs.ContainsKey(_go))
        {
            Debug.LogWarning("回收的物体不是由对象池创建！" + _go);
            return;
        }
        int _id = m_OutObjs[_go];

        m_OutObjs.Remove(_go);

        if (!m_Pool.ContainsKey(_id))
        {
            m_Pool.Add(_id, new Queue<GameObject>());
        }

        if (m_Pool[_id].Count >= MaxCapacity)
        {
            if (lastReturnTimes.ContainsKey(_id))
            {
                lastReturnTimes.Remove(_id);
            }

            Object.Destroy(_go);

            return;
        }

        _go.transform.parent = transform;
        _go.SetActive(false);

        m_Pool[_id].Enqueue(_go);
        
        lastReturnTimes[_id] = Time.time;
    }

    private GameObject GetFromPool(int _id)
    {
        if (!m_Pool.ContainsKey(_id) || m_Pool[_id].Count == 0)
        {
            return null;
        }

        GameObject _obj = m_Pool[_id].Dequeue();

        if (lastReturnTimes.ContainsKey(_id))
        {
            lastReturnTimes.Remove(_id);
        }

        _obj.SetActive(true);
        return _obj;
    }//尝试从对象池获取这个物体

    private IEnumerator CheckShrink()
    {
        var _waitTime = new WaitForSeconds(5f);//每5秒检查一次对象池

        while (true)
        {
            yield return _waitTime;
            Shrink();
        }
    }

    private void Shrink()
    {
        var _toRemove = new List<int>();

        foreach (var _entry in lastReturnTimes)
        {
            int _id = _entry.Key;
            float _lastTime = _entry.Value;

            if (Time.time - _lastTime > MaxIdleTime)
            {
                if (m_Pool.ContainsKey(_id))
                {
                    while (m_Pool[_id].Count > 0)
                    {
                        var _obj = m_Pool[_id].Dequeue();
                        if (_obj != null)
                        {
                            Object.Destroy(_obj);
                        }
                    }
                    _toRemove.Add(_id);
                }
            }
        }
        foreach (int _id in _toRemove)
        {
            if (m_Pool.ContainsKey(_id))
            {
                m_Pool.Remove(_id);
            }
            if (lastReturnTimes.ContainsKey(_id))
            {
                lastReturnTimes.Remove(_id);
            }
        }
    }//收缩对象池
}
