using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadLevelCtrl : MonoBehaviour
{
    // 假设你有一个名为"LoadButton"的Button组件（需要拖拽到Inspector中）
    public Button loadButton;
    bool hasBeenClicked = false;

    private void Awake()
    {
        Object.DontDestroyOnLoad(base.transform.gameObject);
        
        // 为加载按钮添加点击事件监听
            loadButton.onClick.AddListener(OnButtonClick);
    }

    // 新增一个公共方法，用于处理按钮点击事件并启动协程
    public void OnButtonClick()
    {
        if (!hasBeenClicked)
        {
            StartCoroutine(LoadLevelsCoroutine());
            hasBeenClicked = true;
        }
    }

    private IEnumerator LoadLevelsCoroutine()
    {
        yield return SceneManager.LoadSceneAsync("Merge");
        Debug.Log("Merge Level Loaded " + Time.frameCount);
        yield return SceneManager.LoadSceneAsync("LazyLoad", LoadSceneMode.Additive);
        Debug.Log("Chunks Level Loaded " + Time.frameCount);
    }
}