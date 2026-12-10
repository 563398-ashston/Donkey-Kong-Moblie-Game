
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Sounds")]
    public Sound[] sounds;

    private string currentMusic;

    private void Awake()
    {
        // Make sure there is only one AudioManager.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Create an AudioSource for each sound.
        foreach (Sound sound in sounds)
        {
            sound.source = gameObject.AddComponent<AudioSource>();

            sound.source.clip = sound.clip;
            sound.source.volume = sound.volume;
            sound.source.pitch = sound.pitch;
            sound.source.loop = sound.loop;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        // Also choose music for the scene the game starts in.
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
        switch (sceneName)
        {
            case "Front End":
                SwitchMusic("FrontendMusic");
                break;

            case "Level 1":
                SwitchMusic("InGameMusic");
                break;
        }
    }

    public void SwitchMusic(string soundName)
    {
        Sound newMusic = System.Array.Find(
            sounds, sound => sound.name == soundName
        );

        if (newMusic == null)
        {
            Debug.LogWarning("Music not found: " + soundName);
            return;
        }

        // Don't restart the same track if it is already playing.
        if (currentMusic == soundName && newMusic.source.isPlaying)
            return;

        // Stop the previous music.
        if (!string.IsNullOrEmpty(currentMusic))
        {
            Sound oldMusic = System.Array.Find(
                sounds, sound => sound.name == currentMusic
            );

            if (oldMusic != null)
                oldMusic.source.Stop();
        }

        currentMusic = soundName;
        newMusic.source.Play();
    }

    public void PlaySFX(string soundName)
    {
        Sound sound = System.Array.Find(
            sounds, item => item.name == soundName
        );

        if (sound == null)
        {
            Debug.LogWarning("Sound effect not found: " + soundName);
            return;
        }

        // PlayOneShot allows the same effect to play again without
        // restarting an effect that is already playing.
        sound.source.PlayOneShot(sound.clip);
    }

    public void PauseMusic()
    {
        if (string.IsNullOrEmpty(currentMusic))
        {
            Debug.LogWarning("No current music has been selected.");
            return;
        }

        Sound music = System.Array.Find(
            sounds, sound => sound.name == currentMusic
        );

        if (music != null)
            music.source.Pause();
    }

    public void ResumeMusic()
    {
        if (string.IsNullOrEmpty(currentMusic))
            return;

        Sound music = System.Array.Find(
            sounds, sound => sound.name == currentMusic
        );

        if (music != null)
            music.source.UnPause();
    }
}
