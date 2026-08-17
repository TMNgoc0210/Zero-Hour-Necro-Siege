using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider soundEffectSlider;
    [SerializeField] Slider musicSlider;
    
    [Header("Music Selection")]
    [SerializeField] private TextMeshProUGUI musicNameText;
    [SerializeField] private Button prevMusicButton;
    [SerializeField] private Button nextMusicButton;

    private void Start()
    {
        masterSlider.value = SoundManager.masterVolumeMultiplier;
        soundEffectSlider.value = SoundManager.soundEffectVolume;
        musicSlider.value = SoundManager.musicVolume;
        
        UpdateMusicNameDisplay();
    }

    public void UpdateMasterVolume()
    {
        SoundManager.masterVolumeMultiplier = masterSlider.value;
    }

    public void UpdateSoundEffectVolume()
    {
        SoundManager.soundEffectVolume = soundEffectSlider.value;
    }

    public void UpdateMusicVolume()
    {
        SoundManager.musicVolume = musicSlider.value;
    }
    
    public void OnNextMusic()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.NextTrack();
            UpdateMusicNameDisplay();
        }
    }
    
    public void OnPreviousMusic()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PreviousTrack();
            UpdateMusicNameDisplay();
        }
    }
    
    private void UpdateMusicNameDisplay()
    {
        if (musicNameText != null && MusicManager.Instance != null)
        {
            musicNameText.text = MusicManager.Instance.GetCurrentTrackName();
        }
    }
}
