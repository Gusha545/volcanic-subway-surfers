using UnityEngine;

public class TapButtonToJumpDown : MonoBehaviour
{
    // 为了能访问父物体"Character"上的"gravity"变量，这里假设"Character"上有对应的公共属性或方法
    private Game _gameScript;

    private void Start()
    {
        // 在开始阶段找到父物体，并获取其上的Character脚本组件
        GameObject gameObject = GameObject.Find("Game");
        _gameScript = gameObject.GetComponent<Game>();
    }
    public void OnButtonClick()
    {
        _gameScript.TapToJumpDown = 1;
    }
    }