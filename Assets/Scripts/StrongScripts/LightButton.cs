using UnityEngine;
using UnityEngine.UI;

public class LightButton : MonoBehaviour
{
    // 在Inspector面板上拖拽关联"Directional Light"物体到此公共变量
    public GameObject directionalLightObject;
    public Text buttonText;
    public string newButtonText = "";

    public void OnButtonClick()
    {
        // 获取“Directional Light”上的ScriptA组件
        LightChange scriptAComponent = directionalLightObject.GetComponent<LightChange>();

        // 确保找到了ScriptA组件并设置OpenLight变量为0
        if (scriptAComponent != null)
        {
            if (scriptAComponent.openlight == 1)
            {
                newButtonText = "启用环境光0";
                buttonText.text = newButtonText;
                scriptAComponent.openlight = 0;
            }
            else if (scriptAComponent.openlight == 0)
            {
                newButtonText = "启用环境光-1";
                buttonText.text = newButtonText;
                scriptAComponent.openlight = -1;
            }
            else if (scriptAComponent.openlight == -1)
            {
                newButtonText = "启用环境光-2";
                buttonText.text = newButtonText;
                scriptAComponent.openlight = -2;
            }
            else if (scriptAComponent.openlight == -2)
            {
                newButtonText = "启用环境光-3";
                buttonText.text = newButtonText;
                scriptAComponent.openlight = -3;
            }
            else 
            {
                newButtonText = "启用环境光1";
                buttonText.text = newButtonText;
                scriptAComponent.openlight = 1;
            }
        }
    }
}