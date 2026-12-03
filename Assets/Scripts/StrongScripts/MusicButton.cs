using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MusicButton : MonoBehaviour
{
    private int MusicNum;
    [SerializeField] private Button buttonD; // 在Inspector中关联按钮D
    [SerializeField] private GameObject musicPlayer; // 在Inspector中关联包含Audio Source的"MusicPlayer"物体
    [SerializeField] private AudioClip newMusicClip1; // 在Inspector中拖拽指定要更换的音频文件
    [SerializeField] private AudioClip newMusicClip2; // 在Inspector中拖拽指定要更换的音频文件
    [SerializeField] private AudioClip newMusicClip3; // 在Inspector中拖拽指定要更换的音频文件
    [SerializeField] private AudioClip newMusicClip4; // 在Inspector中拖拽指定要更换的音频文件

    void Start()
    {
        MusicNum = 1;
        // 给按钮D添加点击事件监听器
        buttonD.onClick.AddListener(ChangeMusic);
    }

    public void ChangeMusic()
    {
        // 确保musicPlayer存在并且有Audio Source组件
        if (musicPlayer != null && musicPlayer.GetComponent<AudioSource>() != null)
        {
            AudioSource audioSource = musicPlayer.GetComponent<AudioSource>();

            // 停止当前播放的音频
            audioSource.Stop();

            // 更改Audio Clip为新的音乐文件
            if (MusicNum == 1)
            {
                audioSource.clip = newMusicClip2;
                MusicNum = 2;
                audioSource.Play();
                Debug.Log("2");
            }
            else if (MusicNum == 2)
            {
                audioSource.clip = newMusicClip3;
                MusicNum = 3;
                audioSource.Play();
                Debug.Log("3");
            }
            else if (MusicNum == 3)
            {
                audioSource.clip = newMusicClip4;
                MusicNum = 4;
                audioSource.Play();
                Debug.Log("4");
            }
            else
            {
                audioSource.clip = newMusicClip1;
                MusicNum = 1;
                audioSource.Play();
                Debug.Log("1");
            }

            // 播放新的音频
            
        }
        else
        {
            Debug.LogError("MusicPlayer game object or AudioSource component is missing.");
        }
    }

    void OnDestroy()
    {
        // 当脚本销毁时移除按钮D的点击事件监听器，避免内存泄漏
        buttonD.onClick.RemoveListener(ChangeMusic);
    }
}