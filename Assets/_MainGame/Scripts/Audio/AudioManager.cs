//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class AudioManager : MonoBehaviour
//{
//    public static AudioManager Instance;

//    //Audio Sources
//    private AudioSource sfxSource;
//    private AudioSource musicSource;

//    [Header("Manual Sound Effects (Drag your .mp3/.wav here)")]
//    public AudioClip jumpClip;
//    public AudioClip crumbleClip;
//    public AudioClip repairClip;
//    public AudioClip gameOverClip;
//    public AudioClip buttonClickClip;
//    public AudioClip bgMusicClip;

//    private bool isMuted = false;

//    public void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//            DontDestroyOnLoad(gameObject);
//        }
//        else
//        {
//            Destroy(gameObject);
//        }

//        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
//        if (musicSource == null)
//        {
//            musicSource = gameObject.AddComponent<AudioSource>();
//            musicSource.loop = true; // Background music lagatar chalega
//        }

//        // Saved mute setting load karo
//        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
//        ApplyMuteState();
//    }
//    private void OnEnable()
//    {
//        // EventsManager se saare sound events ko connect (subscribe) karo
//        EventsManager.OnPlayerJump += PlayJump;
//        EventsManager.OnTileCrumble += PlayCrumble;
//        EventsManager.OnRepairTriggered += PlayRepair;
//        EventsManager.OnGameStateChanged += HandleGameState;
//    }

//    private void OnDisable()
//    {
//        // Memory leak se bachne ke liye disable par disconnect karo
//        EventsManager.OnPlayerJump -= PlayJump;
//        EventsManager.OnTileCrumble -= PlayCrumble;
//        EventsManager.OnRepairTriggered -= PlayRepair;
//        EventsManager.OnGameStateChanged -= HandleGameState;
//    }
//    public void PlayJump()
//    {
//        PlaySFX(jumpClip);
//    }
//    public void PlayCrumble()
//    {
//        PlaySFX(crumbleClip);
//    }
//    public void PlayRepair()
//    {
//        PlaySFX(repairClip);
//    }
//    public void PlayGameOver() => PlaySFX(gameOverClip);
//    public void PlayButtonClick() => PlaySFX(buttonClickClip);
//    // Settings panel ke Mute toggle button se ye function call hoga
//    public void ToggleMute()
//    {
//        isMuted = !isMuted;
//        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
//        ApplyMuteState();
//    }

//    // Sliders ke liye volume control (0 se 1 tak)
//    public void SetMusicVolume(float value) => musicSource.volume = value;
//    public void SetSFXVolume(float value) => sfxSource.volume = value;

//    private void ApplyMuteState()
//    {
//        sfxSource.mute = isMuted;
//        musicSource.mute = isMuted;
//    }
//    private void PlaySFX(AudioClip clip)
//    {
//        // Agar clip assigned nahi hai ya game muted hai, toh kuch mat karo
//        if (isMuted || clip == null) return;
//        sfxSource.PlayOneShot(clip);
//    }
//    // Start is called before the first frame update
//    void Start()
//    {
        
//    }

//    // Update is called once per frame
//    void Update()
//    {
        
//    }
//}
