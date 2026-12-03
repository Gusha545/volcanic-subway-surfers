using UnityEngine;

public class CommonGravity : MonoBehaviour
{
    // 为了能访问父物体"Character"上的"gravity"变量，这里假设"Character"上有对应的公共属性或方法
    private Character characterComponent; // 声明对父物体"Character"上对应脚本组件的引用

    private void Start()
    {
        // 在开始阶段找到父物体，并获取其上的Character脚本组件
        characterComponent = transform.parent.GetComponent<Character>();
        if (characterComponent == null)
        {
            Debug.LogError("未能在父物体上找到Character脚本");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("CommonGravity"))
        {
            if (characterComponent != null)
            {
                characterComponent.gravity = 200f;
                Debug.Log("角色受到高重力影响，重力值已调整为50f");
            }
        }
    }

    // 如果需要持续影响，则使用 OnTriggerStay
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("CommonGravity") && characterComponent != null)
        {
            characterComponent.gravity = 200f;
        }
    }
}