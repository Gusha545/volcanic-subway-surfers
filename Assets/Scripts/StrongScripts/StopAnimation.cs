using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopAnimation : MonoBehaviour
{
    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnAnimatorMove()
    {
        // 这里可以处理一些与动画同步的动作
    }

    public void OnStopAnimationEvent()
    {
        animator.enabled = false; // 停止整个Animator组件
    }
}
