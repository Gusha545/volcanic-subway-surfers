using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FileButton : MonoBehaviour
{
    private Track track;
    private Game game;
    private bool Initialiseret;
    private int OpenFile;
    public Text buttonText;
    public string newButtonText = "";
    public Button buttonToHide; // 在Inspector面板上拖拽关联需要隐藏的Button组件
    public Button buttonC; // 在Inspector中关联按钮C
    public TrackChunk tutorialTrackChunk; // 在Inspector中关联含有"Check Points"列表的TutorialTrackChunk脚本组件
    private List<TrackChunk.TrackCheckPoint> originalCheckPointsAsCheckPoints; // 用于存储原始检查点列表的副本

    void Start()
    {
        // 获取原始检查点列表并转换为TrackChunk.TrackCheckPoint类型的副本
        if (tutorialTrackChunk.CheckPoints != null)
        {
            originalCheckPointsAsCheckPoints = new List<TrackChunk.TrackCheckPoint>(tutorialTrackChunk.CheckPoints.Count);
            foreach (var point in tutorialTrackChunk.CheckPoints)
            {
                if (point is TrackChunk.TrackCheckPoint checkPoint)
                {
                    originalCheckPointsAsCheckPoints.Add(checkPoint);
                }
            }
        }

        buttonC.onClick.AddListener(ToggleSecondCheckpointAndBeyond);
        OpenFile = 0;
    }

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

    void OnDestroy()
    {
        // 当脚本销毁时移除按钮C的点击事件监听器，避免内存泄漏
        buttonC.onClick.RemoveListener(ToggleSecondCheckpointAndBeyond);
    }

    void ToggleSecondCheckpointAndBeyond()
    {
        if (originalCheckPointsAsCheckPoints != null && originalCheckPointsAsCheckPoints.Count > 1)
        {
            if (tutorialTrackChunk.CheckPoints.Count == originalCheckPointsAsCheckPoints.Count)
            {
                // 删除从第二项开始的所有检查点
                tutorialTrackChunk.CheckPoints.RemoveRange(1, tutorialTrackChunk.CheckPoints.Count - 1);
                Debug.Log("Removed second checkpoint and beyond.");
            }
            else
            {
                // 恢复原始检查点列表
                tutorialTrackChunk.CheckPoints = new List<TrackChunk.TrackCheckPoint>(originalCheckPointsAsCheckPoints);
                Debug.Log("Restored original checkpoints.");
            }
        }
        else
        {
            Debug.LogWarning("Not enough check points to remove the second one or the list was null.");
        }
    }

    public void OnButtonClick()
    {
        if (OpenFile == 0)
        {
            newButtonText = "开启存档";
            buttonText.text = newButtonText;
            OpenFile = 1;
        }
        else
        {
            newButtonText = "关闭存档";
            buttonText.text = newButtonText;
            OpenFile = 0;
        }
    }
}