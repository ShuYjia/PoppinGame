using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public string tag;            // 图层的标签（比如 Layer1, Layer2 ...）
        public float parallaxFactor;  // 视差系数
        public int repeatCount = 3;   // 至少 3，保证左右循环无缝

        [HideInInspector] public Transform[] clones; // 副本数组
        [HideInInspector] public float layerWidth;   // 单张宽度
    }

    public Layer[] layers;

    // 缓存的引用
    Transform camTransform;
    Vector3 previousCameraPos;

    void Awake()
    {
        camTransform = transform;
        previousCameraPos = camTransform.position;
    }

    void Start()
    {
        // 初始化每一层
        for (int li = 0; li < layers.Length; li++)
        {
            Layer layer = layers[li];
            if (string.IsNullOrEmpty(layer.tag))
            {
                Debug.LogWarning("图层未设置标签 (tag). 跳过。");
                continue;
            }

            GameObject obj = GameObject.FindGameObjectWithTag(layer.tag);
            if (obj == null)
            {
                Debug.LogWarning("找不到带标签的图层: " + layer.tag);
                continue;
            }

            // 获取宽度
            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                Debug.LogWarning("图层没有 SpriteRenderer: " + layer.tag);
                continue;
            }

            layer.layerWidth = sr.bounds.size.x;

            // 保证至少 3 个副本
            layer.repeatCount = Mathf.Max(3, layer.repeatCount);
            layer.clones = new Transform[layer.repeatCount];

            // 计算中心偏移（使副本以原位置居中分布，兼容奇/偶 repeatCount）
            float centerOffset = (layer.repeatCount - 1) * 0.5f;
            Vector3 basePos = obj.transform.position;
            Transform parent = obj.transform.parent;

            // 创建副本并排放置
            for (int i = 0; i < layer.repeatCount; i++)
            {
                GameObject clone = Instantiate(obj, parent);
                float x = basePos.x + (i - centerOffset) * layer.layerWidth;
                clone.transform.position = new Vector3(x, basePos.y, basePos.z);
                layer.clones[i] = clone.transform;
            }

            // 删除原始对象，避免重复渲染/碰撞等（原对象已被复制）
            Destroy(obj);
        }
    }

    void Update()
    {
        Vector3 camPos = camTransform.position;
        float deltaX = camPos.x - previousCameraPos.x;

        // 如果相机未沿 X 轴移动，则跳过所有层（节省开销）
        if (Mathf.Approximately(deltaX, 0f))
        {
            previousCameraPos = camPos;
            return;
        }

        for (int li = 0; li < layers.Length; li++)
        {
            Layer layer = layers[li];
            if (layer.clones == null || layer.clones.Length == 0) continue;

            // 计算这一层本帧的移动量
            float moveX = deltaX * layer.parallaxFactor;
            if (Mathf.Approximately(moveX, 0f)) continue;

            float halfExtent = layer.layerWidth * layer.repeatCount * 0.5f;
            float wrapDistance = layer.layerWidth * layer.repeatCount;

            // 合并移动与循环检测到单次遍历，减少开销
            for (int ci = 0; ci < layer.clones.Length; ci++)
            {
                Transform t = layer.clones[ci];
                Vector3 pos = t.position;

                // 移动
                pos.x += moveX;

                // 检查是否超出范围 —— 使用分支比调用 Mathf.Abs + Sign 更快
                float diff = camPos.x - pos.x;
                if (diff > halfExtent)
                {
                    pos.x += wrapDistance;
                }
                else if (diff < -halfExtent)
                {
                    pos.x -= wrapDistance;
                }

                // 只写一次 position
                t.position = pos;
            }
        }

        previousCameraPos = camPos;
    }
}
