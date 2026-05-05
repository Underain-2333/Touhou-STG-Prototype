using UnityEngine;

public class Infinite3DBackground : MonoBehaviour
{
    public Transform bg1;       // 背景1
    public Transform bg2;       // 背景2
    public float moveSpeed; // 总速度
    private Vector3 moveDirection;  // 移动方向向量
    private Vector3 bgSize;         // 背景尺寸

    void Start()
    {
        // 计算单位方向向量 (0, -1, -1)
        moveDirection = Vector3.Normalize(new Vector3(0, -1, -1));

        // 获取背景尺寸 (假设背景是立方体或平面)
        bgSize = bg1.GetComponent<Renderer>().bounds.size;
    }

    void Update()
    {
        // 1. 计算移动向量
        Vector3 moveVector = moveDirection * moveSpeed * Time.deltaTime;

        // 2. 移动两个背景
        bg1.position += moveVector;
        bg2.position += moveVector;

        // 3. 检查并重置位置 (实现无限循环)
        // 计算相机视野边界 (考虑y和z轴)
        float cameraY = Camera.main.transform.position.y;
        float cameraZ = Camera.main.transform.position.z;

        // 计算视野范围 (假设正交相机)
        float orthoSize = Camera.main.orthographicSize;
        float aspect = Camera.main.aspect;

        // y轴视野范围
        float cameraBottom = cameraY - orthoSize;
        float cameraTop = cameraY + orthoSize;

        // z轴视野范围 (需要考虑aspect)
        float cameraDepth = orthoSize * aspect;
        float cameraNear = cameraZ - cameraDepth;
        float cameraFar = cameraZ + cameraDepth;

        // 4. 检查每个背景是否移出视野并重置
        CheckAndReset(bg1, bg2);
        CheckAndReset(bg2, bg1);
    }

    void CheckAndReset(Transform currentBG, Transform referenceBG)
    {
        Vector3 pos = currentBG.position;

        // 检查是否完全移出y轴视野
        bool outOfY = (pos.y + bgSize.y / 2 < Camera.main.transform.position.y - Camera.main.orthographicSize) ||
                      (pos.y - bgSize.y / 2 > Camera.main.transform.position.y + Camera.main.orthographicSize);

        // 检查是否完全移出z轴视野
        bool outOfZ = (pos.z + bgSize.z / 2 < Camera.main.transform.position.z - Camera.main.orthographicSize * Camera.main.aspect) ||
                      (pos.z - bgSize.z / 2 > Camera.main.transform.position.z + Camera.main.orthographicSize * Camera.main.aspect);

        // 如果完全移出视野，重置到另一个背景的对应位置
        if (outOfY && outOfZ)
        {
            // 计算需要移动的距离 (考虑背景尺寸)
            float moveDistance = Vector3.Dot(bgSize, moveDirection);

            // 重置位置 (沿移动方向移动一个背景的距离)
            currentBG.position = referenceBG.position + moveDirection * moveDistance - new Vector3(0, 2.8f, 2.8f);
        }
    }
}