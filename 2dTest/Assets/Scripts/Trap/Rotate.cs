using UnityEngine;

public class Pendulum : MonoBehaviour
{
    public float maxAngle = 40f;     // 最大摆动角度（左右各 maxAngle）
    public float maxSpeed = 2f;      // 最大摆动速度（控制周期）
    private float time;

    void Update()
    {
        // 用时间驱动正弦波
        time += Time.deltaTime * maxSpeed;

        // 计算当前角度（正弦波 * 最大角度）
        float angle = Mathf.Sin(time) * maxAngle;

        // 设置旋转
        transform.localRotation = Quaternion.Euler(0, 0, angle);
    }
}
