using UnityEngine;
using System.Collections;

public class JackColor : MonoBehaviour
{
    public Material targetMaterial;
    public float transitionDuration = 5f; // 渐变持续时间（秒）

    void Start()
    {
        if (targetMaterial != null && targetMaterial.HasProperty("_Color"))
        {
            StartCoroutine(ColorCycle());
        }
        else
        {
            Debug.LogError("Target material is missing or does not have a color property.");
        }
    }

    IEnumerator ColorCycle()
    {
        while (true)
        {
            // 定义起始颜色为当前颜色
            Color startColor = targetMaterial.color;

            // 判断是否从白色到黑色或从黑色到白色
            Color endColor = (startColor == Color.white) ? Color.red : Color.white;

            for (float t = 0f; t < 1f; t += Time.deltaTime / transitionDuration)
            {
                targetMaterial.color = Color.Lerp(startColor, endColor, t);
                yield return null;
            }

            // 渐变结束后设置最终颜色
            targetMaterial.color = endColor;
        }
    }
}