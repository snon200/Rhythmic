using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityStandardAssets.ImageEffects;

public class PlayMusic : MonoBehaviour
{
    public bool invulnerable;

    public delegate void EndDelegate();

    [SerializeField] private GameObject scoreText;
    [SerializeField] private GameObject player;
    [SerializeField] private Transform effectsCanvas;
    [SerializeField] private GameObject passIndicator;
    [SerializeField] private GameObject failIndicator;
    [SerializeField] private AudioClip passClip;
    [SerializeField] private AudioClip failClip;
    [SerializeField] private AudioClip fadeFailClip;

    public static float startTime;
    public static bool failed;
    public void SetFailed(bool value)
    {
        failed = value;
    }

    private bool played = false;
    private bool endEvent = failed;

    private AudioSource audioSource;
    private AudioSource playerAudioSource;
    private VignetteAndChromaticAberration vignette;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        playerAudioSource = player.GetComponent<AudioSource>();
        vignette = Camera.main.GetComponent<VignetteAndChromaticAberration>();
    }

    private void Start()
    {
        startTime = 0;
        SetFailed(false);
        endEvent = failed;
        played = false;
    }

    private void Update()
    {
        //start song when player hits first note
        if (startTime != 0 && !played && !audioSource.isPlaying &&
            Time.time >= ((21f / DifficultySettings.movingSpeed[Difficulty.currDiff]) + startTime))
        {
            audioSource.volume = SettingsManager.data.songVolume;
            audioSource.Play();
            StartCoroutine(OnSongPlayed());
        }

        //song ended
        if (played && !audioSource.isPlaying && GameObject.FindGameObjectsWithTag("Note").Length == 0 && !failed)
        {
            if (!endEvent)
            {
                StartCoroutine(EndScreen(OnPass));
                endEvent = true;
            }
        }

        //player lost
        if (failed && (!invulnerable || Application.platform != RuntimePlatform.WindowsEditor))
        {
            if (!endEvent)
            {
                StartCoroutine(EndScreen(OnFail));
                endEvent = true;
            }
        }
    }

    private IEnumerator OnSongPlayed() //check when song started
    {
        while (GameObject.FindGameObjectsWithTag("Note").Length == 0)
            yield return null;

        played = true;
    }

    //player passed the song
    private void OnPass()
    {
        //save new score
        SettingsManager.newHighScore.name = MenuScript.selectedSongName;
        SettingsManager.newHighScore.score = int.Parse(scoreText.GetComponent<TextMeshProUGUI>().text);
        SettingsManager.newHighScore.difficulty = Difficulty.currDiff;
        SettingsManager.newHighScore.maxCombo = PlayerScript.highestCombo;
        SettingsManager.newHighScore.notesHit = PlayerScript.notesHit;
        SettingsManager.newHighScore.maxNotes = NoteSpawner.notesSpawned;

        //calculate rating
        double maxScore = 0;
        for (int i = 0; i < SettingsManager.newHighScore.maxNotes; i++) //roughly calculate maximum achievable score
            maxScore += (1 + (0.1 * i)) * 100 * ((SettingsManager.newHighScore.difficulty / 2) + 1);
        Debug.Log("score: " + (SettingsManager.newHighScore.score * ((double)SettingsManager.newHighScore.maxNotes / 200)) + "/" + maxScore);
        double rating = (SettingsManager.newHighScore.score * ((double)SettingsManager.newHighScore.maxNotes / 200)) / maxScore; //change rating based on maximum notes in song
        Debug.Log(rating);

        SettingsManager.newHighScore.rating = rating;
    }

    //player failed the song
    private void OnFail()
    {
        SettingsManager.newHighScore = new Song();
    }

    //animate game over animation and invoke end method before returning to menu
    public IEnumerator EndScreen(EndDelegate method)
    {
        //make player drop from level
        player.GetComponent<BoxCollider2D>().enabled = false;
        while (player.GetComponent<Renderer>().isVisible)
            yield return null;

        //fail sound effect
        if (failed)
        {
            playerAudioSource.clip = fadeFailClip;
            playerAudioSource.Play();
        }

        //fade out screen and music
        vignette.blurSpread = 10f;
        float audioVolumeDecrease = audioSource.volume / 100f;
        while (vignette.intensity < 0.8f)
        {
            vignette.intensity += 0.0104f;
            vignette.blur += 0.012f;
            audioSource.volume -= audioVolumeDecrease;
            yield return null;
        }

        //pass/fail indicator animation
        if (failed)
        {
            Instantiate(failIndicator, effectsCanvas);
            playerAudioSource.clip = failClip;
            playerAudioSource.Play();
        }
        else
        {
            Instantiate(passIndicator, effectsCanvas);
            playerAudioSource.clip = passClip;
            playerAudioSource.Play();
        }

        while (playerAudioSource.isPlaying)
            yield return null;

        //invoke on pass/fail method
        method?.Invoke();

        yield return null;
        SceneManager.LoadScene(0);
    }
}