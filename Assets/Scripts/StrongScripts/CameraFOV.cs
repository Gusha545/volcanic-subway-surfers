using UnityEngine;
using UnityEngine.UI;

public class CameraFOV : MonoBehaviour
{
    // 在Inspector面板上拖拽关联"Directional Light"物体到此公共变量
    public GameObject game;
    public Text buttonText;
    public string newButtonText = "";
    private int addFOV=0;

    public void OnButtonClick()
    {
        // 获取“Directional Light”上的ScriptA组件
        Running scriptAComponent = game.GetComponent<Running>();

        // 确保找到了ScriptA组件并设置OpenLight变量为0
        if (scriptAComponent != null)
        {
            if (addFOV==0)
            {
                newButtonText = "关闭广角";
                buttonText.text = newButtonText;
                scriptAComponent.cameraFOV = 90;
                addFOV = 1;
            }
            else
            {
                newButtonText = "开启广角";
                buttonText.text = newButtonText;
                scriptAComponent.cameraFOV = 60;
                addFOV = 0;
            }
        }
    }
}