using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialButton : MonoBehaviour
{
    private Track track;
    private Game game;
    private bool Initialiseret;
    public int OpenTutorial;
    public Text buttonText;
    public string newButtonText = "";
    public Button buttonToHide; // 在Inspector面板上拖拽关联需要隐藏的Button组件
    [SerializeField] private Button buttonA; // 在Inspector中关联按钮A
    [SerializeField] private Button buttonB; // 在Inspector中关联按钮B

    private bool isButtonBVisible = true; // 用于记录按钮B当前是否可见
    // Start is called before the first frame update
    void Start()
    {
        OpenTutorial = 0;
        ShowButtonB();

        // 给按钮A添加点击事件监听器
        buttonA.onClick.AddListener(ToggleButtonB);
    }

    void ToggleButtonB()
    {
        if (!isButtonBVisible)
        {
            // 如果按钮B当前不可见，则显示它
            ShowButtonB();
        }
        else
        {
            // 如果按钮B当前可见，则隐藏它
            HideButtonB();
        }

        // 更新按钮B的状态记录
        isButtonBVisible = !isButtonBVisible;
    }

    void ShowButtonB()
    {
        buttonB.gameObject.SetActive(true);
    }

    void HideButtonB()
    {
        buttonB.gameObject.SetActive(false);
    }
    void OnDestroy()
    {
        // 当脚本销毁时移除按钮A的点击事件监听器，避免内存泄漏
        buttonA.onClick.RemoveListener(ToggleButtonB);
    }

    // Update is called once per frame
    public void Awake()
    {
    }

    public void Update()
    {
        game = Game.Instance;
        Variable<bool> isInGame2 = game.isInGame;
        isInGame2.OnChange = (Variable<bool>.OnChangeDelegate)Delegate.Combine(isInGame2.OnChange, (Variable<bool>.OnChangeDelegate)delegate (bool isInGame)
        {
            if (!isInGame)
            {
                buttonToHide.gameObject.SetActive(true);
            }
            else 
            {
                buttonToHide.gameObject.SetActive(false);
            }
        });

        if (!(game == null) && !Initialiseret)
        {
            track = game.track;
        }
    }
    public void OnButtonClick()
    {
        if (OpenTutorial == 0)
        {
            newButtonText = "开启教程";
            buttonText.text = newButtonText;
            track.IsRunningOnTutorialTrack = false;
            PlayerInfo.Instance.tutorialCompleted = true;
            track.tutorial = false;
            OpenTutorial = 1;
        }
        else 
        {
            newButtonText = "关闭教程";
            buttonText.text = newButtonText;
            track.IsRunningOnTutorialTrack = false;
            PlayerInfo.Instance.tutorialCompleted = false;
            track.tutorial = true;
            OpenTutorial = 0;
        }
    }
}
