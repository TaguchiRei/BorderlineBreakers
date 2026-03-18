using UnityEngine;
using UsefulTools.AutoGenerate;

public class SoundManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource bgmSource;

    [SerializeField]
    private AudioSource seSource;

    [SerializeField]
    private BGMTypeLibrary bgmDatabase;

    [SerializeField]
    private SETypeLibrary seDatabase;

    public static SoundManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayBGM(BGMType bgmType)
    {
        var clip = bgmDatabase.GetClip(bgmType);
        if (clip != null)
        {
            bgmSource.clip = clip;
            bgmSource.Play();
        }
    }

    public void SetBGMVolume(float volume)
    {
        bgmSource.volume = volume;
    }

    public float GetBGMVolume()
    {
        return bgmSource.volume;
    }

    public void SetSEVolume(float volume)
    {
        seSource.volume = volume;
    }

    public float GetSEVolume()
    {
        return seSource.volume;
    }

    public void PlaySE(SEType seType)
    {
        var clip = seDatabase.GetClip(seType);
        if (clip != null)
        {
            seSource.PlayOneShot(clip);
        }
    }
}