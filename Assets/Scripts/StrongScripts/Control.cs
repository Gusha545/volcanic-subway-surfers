using UnityEngine;
using UnityEngine.UI;
public class Control : MonoBehaviour
{
    // 为了能访问父物体"Character"上的"gravity"变量，这里假设"Character"上有对应的公共属性或方法
    private Game gameComponent; // 声明对父物体"Character"上对应脚本组件的引用
    private Game _gameScript;
    public Button UpButtonToShow;
    public Button DownButtonToShow;
    public Button LeftButtonToShow;
    public Button RightButtonToShow;

    private void Start()
    {
        // 在开始阶段找到父物体，并获取其上的Character脚本组件
        GameObject gameObject = GameObject.Find("Game");
        _gameScript = gameObject.GetComponent<Game>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Control"))
        {
            _gameScript.OnTapToJump = 1;
            UpButtonToShow.gameObject.SetActive(true);
            DownButtonToShow.gameObject.SetActive(true);
            LeftButtonToShow.gameObject.SetActive(true);
            RightButtonToShow.gameObject.SetActive(true);
        }
    }

    // 如果需要持续影响，则使用 OnTriggerStay
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Control") && gameComponent != null)
        {
            _gameScript.OnTapToJump = 1;
            UpButtonToShow.gameObject.SetActive(true);
            DownButtonToShow.gameObject.SetActive(true);
            LeftButtonToShow.gameObject.SetActive(true);
            RightButtonToShow.gameObject.SetActive(true);
        }
    }
}