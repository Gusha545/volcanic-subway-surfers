using UnityEngine;

public class CheckFly : MonoBehaviour
{
    // 为了能访问父物体"Character"上的"gravity"变量，这里假设"Character"上有对应的公共属性或方法
    private Character characterComponent; // 声明对父物体"Character"上对应脚本组件的引用
    private CharacterController _characterController;

    private void Start()
    {
        characterComponent = transform.parent.GetComponent<Character>();
        _characterController = transform.parent.GetComponent<CharacterController>();
    }
    private void Update()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        bool isntHidden = _characterController.gameObject.activeSelf;
        if (other.gameObject.CompareTag("CheckFly"))
        {
            if (characterComponent != null)
            {
                if (isntHidden)
                {
                    characterComponent.gravity = 100000f;
                    characterComponent.z = -370f;
                    Invoke("WaitTrue", 5);
                }
            }
        }
    }

    // 如果需要持续影响，则使用 OnTriggerStay
    private void OnTriggerStay(Collider other)
    {
        bool isntHidden = _characterController.gameObject.activeSelf;
        if (other.gameObject.CompareTag("CheckFly") && characterComponent != null)
        {
            if (isntHidden)
            {
                characterComponent.gravity = 100000f;
                characterComponent.z = -370f;
                Invoke("WaitTrue", 5);
            }
        }
    }

    void WaitTrue()
    {
        _characterController.enabled = true;
    }

}