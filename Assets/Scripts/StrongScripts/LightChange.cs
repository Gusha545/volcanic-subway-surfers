using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
public class LightChange : MonoBehaviour
{
    private float colorc;//颜色插值
    private Color lightest;//中午颜色
    private Color lightcolor;//环境光颜色
    private Light sunlight;//太阳光
    private Transform suntransform;//太阳光变换
    private float flag;//变亮或暗
    private float eveningtime;//晚上经过的时间
    private float ax;//太阳光欧拉角x
    public int openlight;
    void Start()
    {
        suntransform = GetComponent<Transform>();
        sunlight = GetComponent<Light>();
        colorc = 1;
        flag = -1;
        ax = 90;
        eveningtime = 0;
        openlight = 1;
    }
    private void Update()
    {
        if (openlight == 1)
        {
            lightest = new Color32(159, 51, 51, 1);
            ChangeLight();
        }
        else if (openlight == 0)
        {
            lightest = new Color32(255,255,255,255);
            lightcolor = Color.Lerp(Color.white, lightest, colorc);//插值
            RenderSettings.skybox.SetColor("_Tint", lightcolor);//设置天空盒颜色
            sunlight.color = lightcolor;//设置太阳光颜色
            RenderSettings.ambientLight = lightcolor;//设置环境光颜色=天空盒
        }
        else if (openlight == -1)
        {
            lightest = new Color32(158, 0, 255, 255);
            lightcolor = Color.Lerp(Color.white, lightest, colorc);//插值
            RenderSettings.skybox.SetColor("_Tint", lightcolor);//设置天空盒颜色
            sunlight.color = lightcolor;//设置太阳光颜色
            RenderSettings.ambientLight = lightcolor;//设置环境光颜色=天空盒
        }
        else if (openlight == -2)
        {
            lightest = new Color32(0, 86, 255, 255);
            lightcolor = Color.Lerp(Color.white, lightest, colorc);//插值
            RenderSettings.skybox.SetColor("_Tint", lightcolor);//设置天空盒颜色
            sunlight.color = lightcolor;//设置太阳光颜色
            RenderSettings.ambientLight = lightcolor;//设置环境光颜色=天空盒
        }
        else if (openlight == -3)
        {
            lightest = new Color32(120, 255, 140, 255);
            lightcolor = Color.Lerp(Color.white, lightest, colorc);//插值
            RenderSettings.skybox.SetColor("_Tint", lightcolor);//设置天空盒颜色
            sunlight.color = lightcolor;//设置太阳光颜色
            RenderSettings.ambientLight = lightcolor;//设置环境光颜色=天空盒
        }
    }
    public void ChangeLight()//改变光颜色
    {
        colorc += 0.1f * flag * Time.deltaTime;
        if (colorc <= 0)//如果是晚上，不变化，时间+1
        {
            flag = 0;
            eveningtime += Time.deltaTime;
            ax = 90;
        }
        else if (colorc >= 1)//如果是中午，开始变暗
        {
            flag = -1;
        }
        if (eveningtime >= 2)//如果晚上已经2秒，开始变亮，归零
        {
            flag = 1;
            eveningtime = 0;
        }
        lightcolor = Color.Lerp(Color.white, lightest, colorc);//插值
        RenderSettings.skybox.SetColor("_Tint", lightcolor);//设置天空盒颜色
        sunlight.color = lightcolor;//设置太阳光颜色
        RenderSettings.ambientLight = lightcolor;//设置环境光颜色=天空盒
    }
    /// <summary>
    /// 返回颜色插值,0~1,小于等于0为晚上
    /// </summary>
    /// <returns></returns>
    public float Getcolorc()
    {
        return colorc;
    }
}