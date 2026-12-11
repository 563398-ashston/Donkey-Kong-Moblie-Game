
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

        if (currentMusic == soundName && newMusic.source.isPlaying)
            return;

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

        sound.source.PlayOneShot(sound.clip);
    }

    // Play looping sound effects
    public void PlayLoopingSFX(string soundName)
    {
        Sound sound = System.Array.Find(
            sounds, item => item.name == soundName
        );

        if (sound == null)
        {
            Debug.LogWarning("Sound effect not found: " + soundName);
            return;
        }

        if (!sound.source.isPlaying)
        {
            sound.source.loop = true;
            sound.source.clip = sound.clip;
            sound.source.Play();
        }
    }

    // Stop a sound effect
    public void StopSFX(string soundName)
    {
        Sound sound = System.Array.Find(
            sounds, item => item.name == soundName
        );

        if (sound == null)
        {
            Debug.LogWarning("Sound effect not found: " + soundName);
            return;
        }

        sound.source.Stop();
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
