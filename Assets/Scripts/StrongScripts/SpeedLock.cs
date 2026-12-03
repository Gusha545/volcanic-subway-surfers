using UnityEngine;

public class SpeedLock : MonoBehaviour
{
    // 为了能访问父物体"Character"上的"gravity"变量，这里假设"Character"上有对应的公共属性或方法
    private Game gameComponent; // 声明对父物体"Character"上对应脚本组件的引用
    private Game _gameScript;
    public float amin = 135f;
    public float bmax = 135f;

    private void Start()
    {
        // 在开始阶段找到父物体，并获取其上的Character脚本组件
        GameObject gameObject = GameObject.Find("Game");
        _gameScript = gameObject.GetComponent<Game>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("SpeedLock"))
        {
            _gameScript.speed.min = amin;
            _gameScript.speed.max = bmax;

        }
    }

    // 如果需要持续影响，则使用 OnTriggerStay
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("SpeedLock") && gameComponent != null)
        {
            _gameScript.speed.min = amin;
            _gameScript.speed.max = bmax;
        }
    }
}