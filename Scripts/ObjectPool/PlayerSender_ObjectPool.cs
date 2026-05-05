using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSender_ObjectPool : MonoBehaviour
{
    private Dictionary<int, Queue<GameObject>> m_Pool = new Dictionary<int, Queue<GameObject>>();//字典对象池

    private Dictionary<int, float> lastReturnTimes = new Dictionary<int, float>();//标记返回对象池的最后时间

    private Dictionary<GameObject, int> m_OutObjs = new Dictionary<GameObject, int>();//标记离开对象池的物体

    public GameObject CreateSender(GameObject _sender, Transform _parent)
    {
        int _id = _sender.GetInstanceID();

        GameObject _go = GetFromPool(_id);

        if (_go == null)
        {
            _go = Instantiate(_sender, _parent.transform.position, Quaternion.identity, _parent.transform);
            if (!m_Pool.ContainsKey(_id))
            {
                m_Pool.Add(_id, new Queue<GameObject>());
            }
        }
        _go.transform.parent = _parent;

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

        _go.transform.parent = transform;
        _go.SetActive(false);

        m_Pool[_id].Enqueue(_go);
        m_OutObjs.Remove(_go);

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
}
