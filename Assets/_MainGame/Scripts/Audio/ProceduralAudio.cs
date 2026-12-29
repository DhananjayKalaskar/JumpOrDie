using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProceduralAudio : MonoBehaviour
{
    public static ProceduralAudio Instance { get; private set; }
    private AudioSource source;
    private bool isMuted = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        source = gameObject.AddComponent<AudioSource>();
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
    }

    private void OnEnable()
    {
        EventsManager.OnPlayerJump += PlayJump;
        EventsManager.OnTileCrumble += PlayCrumble;
        EventsManager.OnRepairTriggered += PlayRepair;
        EventsManager.OnGameStateChanged += HandleState;
    }

    private void OnDisable()
    {
        EventsManager.OnPlayerJump -= PlayJump;
        EventsManager.OnTileCrumble -= PlayCrumble;
        EventsManager.OnRepairTriggered -= PlayRepair;
        EventsManager.OnGameStateChanged -= HandleState;
    }

    public void UnlockAudio() => AudioListener.pause = false;

    public void ToggleMute()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        source.mute = isMuted;
    }

    private void HandleState(GameState state)
    {
        if (state == GameState.GameOver) PlayGameOver();
    }

    private void PlayJump() { if (!isMuted) source.PlayOneShot(CreateTone(440f, 0.08f, true)); }
    private void PlayCrumble() { if (!isMuted) source.PlayOneShot(CreateTone(140f, 0.12f, false)); }
    private void PlayRepair() { if (!isMuted) source.PlayOneShot(CreateTone(660f, 0.15f, true)); }
    private void PlayGameOver() { if (!isMuted) source.PlayOneShot(CreateTone(100f, 0.35f, false)); }

    private AudioClip CreateTone(float frequency, float duration, bool pitchUp)
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float freq = pitchUp ? Mathf.Lerp(frequency, frequency * 1.8f, t) : Mathf.Lerp(frequency, frequency * 0.4f, t);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate)) * (1f - t);
        }
        AudioClip clip = AudioClip.Create("Tone", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
