using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    
    [SerializeField] private AudioClip[] musicTracks;
    [SerializeField] private string[] trackNames;
    [SerializeField] [Range(0.5f, 2f)] private float volumeMultiplier = 1.2f;
    
    private AudioSource audioSource;
    private static int currentTrackIndex = 0;
    
    public static int CurrentTrackIndex => currentTrackIndex;
    public int TrackCount => musicTracks != null ? musicTracks.Length : 0;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
            
            audioSource.loop = true;
            audioSource.playOnAwake = false;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        if (musicTracks != null && musicTracks.Length > 0)
        {
            PlayTrack(currentTrackIndex);
        }
    }
    
    private void Update()
    {
        if (audioSource != null)
        {
            audioSource.volume = SoundManager.musicVolume * SoundManager.masterVolumeMultiplier * volumeMultiplier;
        }
    }
    
    public void PlayTrack(int index)
    {
        if (musicTracks == null || index < 0 || index >= musicTracks.Length)
            return;
            
        currentTrackIndex = index;
        audioSource.clip = musicTracks[index];
        audioSource.Play();
    }
    
    public void NextTrack()
    {
        if (musicTracks == null || musicTracks.Length == 0) return;
        int nextIndex = (currentTrackIndex + 1) % musicTracks.Length;
        PlayTrack(nextIndex);
    }
    
    public void PreviousTrack()
    {
        if (musicTracks == null || musicTracks.Length == 0) return;
        int prevIndex = (currentTrackIndex - 1 + musicTracks.Length) % musicTracks.Length;
        PlayTrack(prevIndex);
    }
    
    public string GetCurrentTrackName()
    {
        if (trackNames != null && currentTrackIndex < trackNames.Length && !string.IsNullOrEmpty(trackNames[currentTrackIndex]))
            return trackNames[currentTrackIndex];
        if (musicTracks != null && currentTrackIndex < musicTracks.Length && musicTracks[currentTrackIndex] != null)
            return musicTracks[currentTrackIndex].name;
        return "No Music";
    }
}
