using UnityEngine;
using System.Collections;

public class ColorfulLight : MonoBehaviour
{
    public Light targetLight; // 通过Inspector将你想要控制的Light组件拖到这里
    public Color[] colorsToCycle; // 你想循环变换的一组颜色
    public float colorChangeSpeed = 1f; // 颜色变化的速度

    private int currentColorIndex = 0;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime * colorChangeSpeed;
        if (timer >= 1f)
        {
            timer -= 1f;
            currentColorIndex = (currentColorIndex + 1) % colorsToCycle.Length;
        }

        // 根据当前时间索引获取颜色并应用到目标光源上
        targetLight.color = Color.Lerp(targetLight.color, colorsToCycle[currentColorIndex], timer);
    }
}