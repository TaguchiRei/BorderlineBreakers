using UnityEngine;
using UnityEngine.SceneManagement;
using UsefulTools.AutoGenerate;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void LoadScene(InListSceneName sceneName)
    {
        SceneManager.LoadScene(sceneName.ToString());
        switch (sceneName)
        {
            case InListSceneName.Title:
                SoundManager.Instance.PlayBGM(BGMType.BGM_Title);
                break;
            case InListSceneName.InGame:
                SoundManager.Instance.PlayBGM(BGMType.BGM_InGame);
                break;
        }
    }
}
