using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class Song
{
    public string name;
    public double rating;
    public int score;
    public int difficulty;
    public int maxCombo;
    public int notesHit;
    public int maxNotes;
    public float length;
}

[Serializable]
public class MenuData
{
    public float songVolume = 0.3f;
    public float sfxVolume = 0.3f;
    public int difficulty = 0;
    public string backgroundPath = "/mnt/sdcard/Rhythmic/Backgrounds";
    public string backgroundImage = "background.jpg";
    public List<Song> songs; //song highscores
    public List<Song> songData; //song lengths
    public string musicPath = "/mnt/sdcard/music";
    public bool buttonControls = false;
}

public class SettingsManager : MonoBehaviour
{
    [HideInInspector] public bool newHighscoreReached = false;
    public GameObject musicFolderError;

    [SerializeField] private TMP_Dropdown difficultyDropdown;
    [SerializeField] private InputField musicInputField;
    [SerializeField] private InputField backgroundInputField;
    [SerializeField] private Toggle buttonControlsToggle;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private GameObject background;
    [SerializeField] private GameObject highscoreInfo;
    [SerializeField] private GameObject mainCanvasAnimObj;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioClip highscoreNotification;
    [SerializeField] private AudioClip[] defaultSongs;
    [SerializeField] private float[] highscoreAnimTime;
    [SerializeField] private float[] highscoreAnimScale;
    private MenuScript menuScript;

    public static MenuData data = new MenuData();
    public static Song newHighScore = new Song();
    public static WWW newBackground;

    private const string pathStart = "/mnt/sdcard/Rhythmic";
    private const string musicFolder = "/mnt/sdcard/music";
    private const string backgroundFolder = "/mnt/sdcard/Rhythmic/Backgrounds";
    private const float defaultVolume = 0.672f;

    private void Awake() => menuScript = GetComponent<MenuScript>();

    private void Start()
    {
        //check directories exist
        if (!Directory.Exists(pathStart))
        {
            Directory.CreateDirectory(pathStart);
            Directory.CreateDirectory(backgroundFolder);
        }
        if (!Directory.Exists(data.musicPath))
            Directory.CreateDirectory(data.musicPath);

        Load();

        if (newHighScore.name != null)
            SaveHighScore();
    }

    public void Save()
    {
        BinaryFormatter bf = new BinaryFormatter();
        FileStream menuFile = File.Create(pathStart + "/settings.dat");

        bf.Serialize(menuFile, data);
        menuFile.Close();
    }

    public void Load()
    {
        if (File.Exists(pathStart + "/settings.dat"))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream menuFile = File.Open(pathStart + "/settings.dat", FileMode.Open);
            data = (MenuData)bf.Deserialize(menuFile);
            menuFile.Close();
        }
        else //first launch
        {
            SaveDefaultSongs();
        }

        SetParameters();
    }

    private void SetParameters()
    {
        //volume
        volumeSlider.value = data.songVolume;
        audioSource.volume = data.songVolume;
        sfxSlider.value = data.sfxVolume;
        sfxAudioSource.volume = data.sfxVolume;

        //difficulty
        Difficulty.currDiff = data.difficulty;
        difficultyDropdown.value = data.difficulty;

        //background
        SetBackgroundByName(data.backgroundImage);

        //music folder
        musicInputField.text = data.musicPath;
        menuScript.GetSongs();

        //background folder
        backgroundInputField.text = data.backgroundPath;

        //button controls
        buttonControlsToggle.SetIsOnWithoutNotify(data.buttonControls);
    }

    //change background by image file name
    private void SetBackgroundByName(string background)
    {
        if (Directory.Exists(data.backgroundPath))
        {
            bool found = false;
            DirectoryInfo imageFolder = new DirectoryInfo(data.backgroundPath);
            FileInfo[] fileinfo = imageFolder.GetFiles();
            for (int i = 0; i < fileinfo.Length; i++)
            {
                if (fileinfo[i].Name.Equals(background))
                {
                    found = true;
                    newBackground = new WWW("file:///" + imageFolder.GetFiles()[i].FullName);
                    ChangeBackground();

                    break;
                }
            }

            if (!found)
                SaveDefaultBackground();
        }
        else
            SaveDefaultBackground();
    }

    //save default background to background folder if folder is empty
    private void SaveDefaultBackground()
    {
        if (Directory.Exists(data.backgroundPath))
        {
            DirectoryInfo imageFolder = new DirectoryInfo(data.backgroundPath);
            if (imageFolder.GetFiles().Length == 0)
            {
                File.WriteAllBytes(data.backgroundPath + "/background.jpg", background.GetComponent<Image>().sprite.texture.EncodeToJPG());

                SetBackgroundByName("background.jpg");
                data.backgroundImage = "background.jpg";
            }
        }
        else
        {
            Directory.CreateDirectory(data.backgroundPath);

            File.WriteAllBytes(data.backgroundPath + "/background.jpg", background.GetComponent<Image>().sprite.texture.EncodeToJPG());

            SetBackgroundByName("background.jpg");
            data.backgroundImage = "background.jpg";
        }
    }

    //save default songs to device
    private void SaveDefaultSongs()
    {
        Debug.Log("save default songs");

        foreach (AudioClip clip in defaultSongs)
                SavWav.Save(clip.name, clip);

        menuScript.GetSongs();
    }

    //song volume slider value changed
    public void ChangeSongVolume()
    {
        data.songVolume = volumeSlider.value;
        audioSource.volume = data.songVolume;

        Save();
    }

    //sfx volume slider value changed
    public void ChangeSfxVolume()
    {
        Debug.Log("change song volume");
        data.sfxVolume = sfxSlider.value;
        sfxAudioSource.volume = data.sfxVolume;

        Save();
    }

    //difficulty dropdown value changed
    public void ChangeDifficulty()
    {
        data.difficulty = difficultyDropdown.value;
        Difficulty.currDiff = data.difficulty;

        //change difficulty text color
        switch (data.difficulty)
        {
            case 0:
                difficultyDropdown.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 255, 0); //green
                difficultyDropdown.GetComponent<RectTransform>().sizeDelta = new Vector2(250, 80);
                break;

            case 1:
                difficultyDropdown.GetComponentInChildren<TextMeshProUGUI>().color = new Color(255, 255, 0); //yellow
                difficultyDropdown.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 80);
                break;

            case 2:
                difficultyDropdown.GetComponentInChildren<TextMeshProUGUI>().color = new Color(255, 0, 0); //red
                difficultyDropdown.GetComponent<RectTransform>().sizeDelta = new Vector2(250, 80);
                break;
        }

        Save();
    }
    
    //set new background as background image
    public void ChangeBackground()
    {
        Texture2D tex = new Texture2D(1, 1);
        newBackground.LoadImageIntoTexture(tex);

        background.GetComponent<Image>().sprite = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));

        Save();
    }

    //save default songs to device if not in songs folder
    public void CheckNewSongs()
    {
        if (menuScript.newSongs.Count < defaultSongs.Length)
        {
            SaveDefaultSongs();
        }
    }

    //change music folder path
    public void ChangeMusicPath()
    {
        data.musicPath = musicInputField.text;
        if (data.musicPath.Equals(""))
        {
            data.musicPath = "/mnt/sdcard";
            musicInputField.text = data.musicPath;
        }

        try
        {
            musicFolderError.SetActive(false);
            menuScript.GetSongs();
        }
        catch
        {
            musicFolderError.SetActive(true);
        }

        Save();
    }

    //change background folder path
    public void ChangeBackgroundPath()
    {
        data.backgroundPath = backgroundInputField.text;
        if (data.backgroundPath.Equals("")) //input field empty
        {
            data.backgroundPath = backgroundFolder;
            backgroundInputField.text = data.backgroundPath;
        }
        else if (!Directory.Exists(data.backgroundPath)) //directory empty
        {
            Directory.CreateDirectory(data.backgroundPath);
        }

        SaveDefaultBackground();

        Save();
    }

    //toggle button controls
    public void ToggleButtonControls()
    {
        data.buttonControls = buttonControlsToggle.isOn;

        Save();
    }

    //restore player settings to default
    public void ResetSettings()
    {
        volumeSlider.value = defaultVolume;
        ChangeSongVolume();

        sfxSlider.value = defaultVolume;
        ChangeSfxVolume();

        musicInputField.text = musicFolder;
        ChangeMusicPath();

        backgroundInputField.text = backgroundFolder;
        ChangeBackgroundPath();

        buttonControlsToggle.isOn = false;
        ToggleButtonControls();

        Save();
    }

    private void SaveHighScore()
    {
        bool rankExists = false;

        if (data.songs != null && newHighScore.name != null)
        {
            foreach (Song song in data.songs)
            {
                if (song.name.Equals(newHighScore.name))
                {
                    rankExists = true;
                    if (newHighScore.score > song.score) //new highscore
                    {
                        song.score = newHighScore.score;
                        song.rating = newHighScore.rating;
                        song.difficulty = newHighScore.difficulty;
                        song.maxCombo = newHighScore.maxCombo;
                        song.notesHit = newHighScore.notesHit;
                        song.maxNotes = newHighScore.maxNotes;

                        Save();

                        if (!PlayerPrefs.GetString("username").Equals(""))
                            GetComponent<Leaderboard>().SaveScore();

                        newHighscoreReached = true;
                    }

                    break;
                }
            }
        }
        else
        {
            data.songs = new List<Song>();
        }

        if (!rankExists && newHighScore.name != null)
        {
            data.songs.Add(newHighScore);

            Save();

            if (!PlayerPrefs.GetString("username").Equals(""))
                GetComponent<Leaderboard>().SaveScore();

            newHighscoreReached = true;
        }
    }

    public void PlayHighscoreAnim()
    {
        if (newHighscoreReached)
            StartCoroutine(newHighscoreAnim());
    }

    //play new highscore notification animation
    private IEnumerator newHighscoreAnim()
    {
        //check if menu enter animation is playing or if loading score
        while (mainCanvasAnimObj.GetComponent<Animation>().isPlaying || menuScript.loadingImages[3].activeSelf)
            yield return null;

        float elapsedTime = 0;
        RectTransform rectTransform = highscoreInfo.GetComponent<RectTransform>();

        sfxAudioSource.clip = highscoreNotification;
        sfxAudioSource.Play();

        while (elapsedTime <= highscoreAnimTime[0]) //first part of animation
        {
            rectTransform.localScale = Vector2.Lerp(new Vector2(highscoreAnimScale[0], highscoreAnimScale[0]), new Vector2(highscoreAnimScale[1], highscoreAnimScale[1]), elapsedTime / highscoreAnimTime[0]);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        highscoreInfo.transform.Find("newHighscoreParticles").GetComponent<ParticleSystem>().Play();

        while (elapsedTime <= highscoreAnimTime[1] && elapsedTime > highscoreAnimTime[0]) //second part of animation
        {
            rectTransform.localScale = Vector2.Lerp(new Vector2(highscoreAnimScale[1], highscoreAnimScale[1]), Vector2.one, elapsedTime / highscoreAnimTime[1]);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
}