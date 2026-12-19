using UnityEngine;

public class SoundEffectsManager : MonoBehaviour
{
    public static SoundEffectsManager Instance;

    [Header("Volume Controls")]
    [Range(0f, 1f)] public float masterVolume = 0.7f;
    [Range(0f, 1f)] public float rollMaxVolume = 0.25f;

    private AudioSource sfxSource;
    private AudioSource rollSource;

    private AudioClip wallHitClip;
    private AudioClip checkpointClip;
    private AudioClip holeFallClip;
    private AudioClip levelWinClip;
    private AudioClip uiClickClip;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAudio();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void SetupAudio()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        rollSource = gameObject.AddComponent<AudioSource>();
        rollSource.loop = true;
        rollSource.playOnAwake = false;
        rollSource.clip = CreateRollLoopClip();
        rollSource.volume = 0f;
        rollSource.Play();

        wallHitClip = CreateWallHitClip();
        checkpointClip = CreateCheckpointClip();
        holeFallClip = CreateHoleFallClip();
        levelWinClip = CreateLevelWinClip();
        uiClickClip = CreateUiClickClip();
    }

    public void UpdateRollSound(float ballSpeed)
    {
        if (rollSource == null) return;
        float t = Mathf.Clamp01(ballSpeed / 8f);
        rollSource.volume = Mathf.Lerp(0f, rollMaxVolume * masterVolume, t);
        rollSource.pitch = Mathf.Lerp(0.75f, 1.45f, t);
    }

    public void PlayWallHit(float impactSpeed)
    {
        float vol = Mathf.Clamp01(impactSpeed / 7f) * 0.6f * masterVolume;
        if (vol > 0.04f)
            sfxSource.PlayOneShot(wallHitClip, vol);
    }

    public void PlayCheckpoint() => sfxSource.PlayOneShot(checkpointClip, 0.75f * masterVolume);
    public void PlayHoleFall() => sfxSource.PlayOneShot(holeFallClip, 0.8f * masterVolume);
    public void PlayLevelWin() => sfxSource.PlayOneShot(levelWinClip, 0.9f * masterVolume);
    public void PlayButtonClick() => sfxSource.PlayOneShot(uiClickClip, 0.6f * masterVolume);

    // --- PROCEDURAL SOUND GENERATORS ---

    AudioClip CreateRollLoopClip()
    {
        int sampleRate = 44100;
        int samples = sampleRate * 1;
        float[] data = new float[samples];
        System.Random rng = new System.Random(42);
        float filter = 0f;

        for (int i = 0; i < samples; i++)
        {
            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            filter = 0.92f * filter + 0.08f * white; // Smooth low rumble
            float hum = Mathf.Sin(2f * Mathf.PI * 95f * i / sampleRate) * 0.15f;
            data[i] = (filter * 1.8f + hum);
        }

        AudioClip clip = AudioClip.Create("RollLoop", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateWallHitClip()
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * 0.09f);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Exp(-t * 28f);
            float freq = Mathf.Lerp(260f, 110f, t);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / sampleRate) * env;
        }
        AudioClip clip = AudioClip.Create("WallHit", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateCheckpointClip()
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * 0.32f);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Exp(-t * 7f);
            float freq = (t < 0.45f) ? 587.33f : 880f; // D5 -> A5 chime
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / sampleRate) * env * 0.7f;
        }
        AudioClip clip = AudioClip.Create("Checkpoint", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateHoleFallClip()
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * 0.38f);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Exp(-t * 5f);
            float freq = Mathf.Lerp(420f, 95f, t); // Descending sweep
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / sampleRate) * env * 0.75f;
        }
        AudioClip clip = AudioClip.Create("HoleFall", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateLevelWinClip()
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * 0.25f); // short 0.25s ping
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Exp(-t * 10f); // fast smooth fade-out
            float freq = 880f;               // single clean A5 ping
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / sampleRate) * env * 0.65f;
        }
        AudioClip clip = AudioClip.Create("LevelWin", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateUiClickClip()
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * 0.05f);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Exp(-t * 35f);
            data[i] = Mathf.Sin(2f * Mathf.PI * 950f * i / sampleRate) * env * 0.6f;
        }
        AudioClip clip = AudioClip.Create("UiClick", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}