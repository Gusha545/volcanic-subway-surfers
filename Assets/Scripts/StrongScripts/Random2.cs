using System.Collections.Generic;
using UnityEngine;

public class Random2 : Selector
{
    public RandomTrain _gameScript;
    private bool hasRandomizedThisFrame = false; // 新增：用于标记每帧是否已进行过随机选择

    private void Start()
    {
    }
    void Update()
    {
        if (_gameScript.random==1)
        {
            PerformRandomSelection();
            hasRandomizedThisFrame = true; // 标记本帧已执行过随机选择
        }

        // 如果你希望限制每帧只随机选择一次，可以使用以下代码：
        if (hasRandomizedThisFrame)
        {
            hasRandomizedThisFrame = false; // 恢复为未执行状态，等待下一次按键
        }
    }

    public override void PerformSelection(List<GameObject> objectsToVisit)
    {
        PerformRandomSelection(objectsToVisit);
    }

    private void PerformRandomSelection(List<GameObject> objectsToVisit = null)
    {
        Invoke("EndRandom", 1);
        int num = Random.Range(0, base.transform.childCount);
        for (int i = 0; i < base.transform.childCount; i++)
        {
            GameObject gameObject = base.transform.GetChild(i).gameObject;
            if (i == num)
            {
                if (objectsToVisit != null)
                {
                    objectsToVisit.Add(gameObject);
                }
                else
                {
                    gameObject.SetActiveRecursively(true); // 激活选中的子物体
                    foreach (Transform child in base.transform)
                    {
                        if (child.gameObject != gameObject)
                        {
                            child.gameObject.SetActiveRecursively(false); // 隐藏其他未被选中的子物体
                        }
                    }
                }
            }
            else
            {
                gameObject.SetActiveRecursively(false);
            }
        }
    }
    void EndRandom()
    {
        _gameScript.random = 0;
    }
}