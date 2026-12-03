using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndStatement : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Invoke("SwitchScene", 1);
    }

    private void Awake()
    {
        Object.DontDestroyOnLoad(base.transform.gameObject);
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    void SwitchScene()
    {
        // 切换到指定的场景
        SceneManager.LoadSceneAsync("LoadScene");
        SceneManager.LoadSceneAsync("LazyLoad", LoadSceneMode.Additive);
    }
}
