using Firebase.Database;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuScript : MonoBehaviour
{
    #region variables

    [HideInInspector] public bool inSongSelect = false;
    public GameObject songSearchInput;
    public List<Song> newSongs = new List<Song>();
    public GameObject[] loadingImages;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Canvas songListCanvas;
    [SerializeField] private Canvas leaderboardCanvas;
    [SerializeField] private GameObject songTemplate;
    [SerializeField] private GameObject scrollViewContent;
    [SerializeField] private GameObject scrollViewScrollbar;
    [SerializeField] private GameObject songName;
    [SerializeField] private GameObject songNameBackground;
    [SerializeField] private GameObject audioSource;
    [SerializeField] private GameObject songFolderError;
    [SerializeField] private GameObject instructions;
    [SerializeField] private GameObject usernamePanel;
    [SerializeField] private GameObject permissionPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject loadLengthPanel;
    [SerializeField] private GameObject songScrollBar;
    [SerializeField] private InputField setNameInputField;
    [SerializeField] private InputField changeNameInputField;
    [SerializeField] private TextMeshProUGUI[] highscoreInfo;
    [SerializeField] private GameObject[] instructionScreens;
    [SerializeField] private int startSong;

    public static int selectedSong = 0;
    public static string selectedSongName = "GoodPixels - Bass Bot";
    public static bool duringPanelAnim = false;
    public static int currentHighscore;

    private AndroidJavaClass UnityPlayer;
    private AndroidJavaObject currentActivity;
    private AndroidJavaObject context;

    private DirectoryInfo dataDir;
    private string path;
    private bool gettingSongs = false;
    private bool updateScore = false;
    private bool validUsername = false;
    private bool firstSongListAnimPlayed = false;
    private float songScrollViewY = 0;
    private bool setSongsLength = false;
    private bool gettingSongsLength = false;

    private Leaderboard leaderboardScript;
    private SettingsManager settingsManagerScript;

    #endregion variables

    private void Awake()
    {
        leaderboardScript = GetComponent<Leaderboard>();
        settingsManagerScript = GetComponent<SettingsManager>();
    }

    private void Start()
    {
        Debug.Log(Application.persistentDataPath);
        ToastMessage(Application.persistentDataPath);

        if (Application.platform == RuntimePlatform.Android)
        {
            UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            currentActivity = UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            context = currentActivity.Call<AndroidJavaObject>("getApplicationContext");

            if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite))
            {
                permissionPanel.SetActive(true);
            }
        }

        //set loading false
        foreach (GameObject img in loadingImages)
            img.SetActive(false);

        //check if username is set
        Debug.Log("my username: " + PlayerPrefs.GetString("username"));
        if (PlayerPrefs.GetString("username").Equals(""))
            usernamePanel.SetActive(true);
        else
            changeNameInputField.text = PlayerPrefs.GetString("username");

        //get first song
        StartCoroutine(GetFirstSong());
    }

    private void Update()
    {
        if (updateScore)
            if (!gettingSongs)
            {
                StartCoroutine(updateHighscore());
                updateScore = false;
            }
    }

    private IEnumerator GetFirstSong()
    {
        Loading(3, true);
        yield return null;

        path = SettingsManager.data.musicPath;
        dataDir = new System.IO.DirectoryInfo(path);
        
        try
        {
            FileInfo[] fileinfo = dataDir.GetFiles();
            for (int i = 0; i < fileinfo.Length; i++)
            {
                if (fileinfo[i].Name.Contains(selectedSongName))
                    selectedSong = i;
            }
        } catch (Exception ex)
        {
            Debug.Log("Couldn't find song folder");
            ToastMessage("Couldn't find song folder");
        }
        
        yield return null;

        updateCurrentSong();
        PlaySong();
    }
    
    //open/close load song length panel in song select
    public void ToggleLoadSongLengthPanel()
    {
        loadLengthPanel.SetActive(!loadLengthPanel.activeSelf);
    }

    //open/close settings menu
    public void ToggleSettings()
    {
        settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    //request storage write permissions
    public void RequestPermission()
    {
        Permission.RequestUserPermission(Permission.ExternalStorageWrite);
        permissionPanel.SetActive(false);
    }

    //change between 2 canvases, when one is active and the other isn't
    private void ChangeCanvas(Canvas canvas1, Canvas canvas2)
    {
        mainCanvas.transform.GetChild(0).GetComponent<Animation>().playAutomatically = false;

        if (canvas1.gameObject.activeSelf)
        {
            canvas1.transform.GetChild(0).GetComponent<panelAnim>().Disable();

            canvas2.gameObject.SetActive(true);
            canvas2.transform.GetChild(0).GetComponent<panelAnim>().Enable();
        }
        else
        {
            canvas2.transform.GetChild(0).GetComponent<panelAnim>().Disable();

            canvas1.gameObject.SetActive(true);
            canvas1.transform.GetChild(0).GetComponent<panelAnim>().Enable();
        }
    }

    public void OpenLeaderboard()
    {
        StartCoroutine(openLeaderboard());
    }

    //open leaderboard canvas and load scores
    private IEnumerator openLeaderboard()
    {
        Loading(0, true);
        yield return null;

        if (mainCanvas.gameObject.activeSelf)
            leaderboardScript.LoadScores();

        ChangeCanvas(mainCanvas, leaderboardCanvas);

        leaderboardScript.scrollViewContent.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -600);

        Loading(0, false);
    }

    //check if username is valid and if so change username
    public void SetUserName()
    {
        string newName = PlayerPrefs.GetString("username");
        if (mainCanvas.gameObject.activeSelf)
            newName = setNameInputField.text;
        else
            newName = changeNameInputField.text;

        string error = "Please enter a valid user name.";
        if (!PlayerPrefs.GetString("username").Equals(null) && !newName.Equals("")) //check if username field empty
        {
            //check if username is already taken
            bool taken = false;
            DataSnapshot users = leaderboardScript.lastSnapshot;
            foreach (DataSnapshot user in users.Children)
            {
                if (user.Child("username").Value.Equals(newName))
                {
                    taken = true;
                    break;
                }
            }
            if (!taken)
            {
                validUsername = true;
                PlayerPrefs.SetString("username", newName);
                usernamePanel.SetActive(false);

                return;
            }
            else
            {
                error = "User name is already taken.";
            }
        }
        else
        {
            error = "Please enter a user name.";
        }

        validUsername = false;
        ToastMessage(error); //toast error
    }

    //toast pop up with message
    public void ToastMessage(string message)
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            AndroidJavaClass Toast = new AndroidJavaClass("android.widget.Toast");
            AndroidJavaObject javaString = new AndroidJavaObject("java.lang.String", message);
            AndroidJavaObject toast = Toast.CallStatic<AndroidJavaObject>("makeText", context, javaString, Toast.GetStatic<int>("LENGTH_LONG"));
            toast.Call("show");
        }
        else
        {
            Debug.Log(message);
        }
    }

    public void ChangeUserName()
    {
        StartCoroutine(changeUserName());
    }

    private IEnumerator changeUserName()
    {
        SetUserName();
        yield return new WaitForEndOfFrame();

        Debug.Log("validUsername - " + validUsername);
        if (validUsername)
        {
            leaderboardScript.SaveScore();
        } else
        {
            ToastMessage("Username already taken");
        }
    }

    //open instructions
    public void StartInstructions()
    {
        instructions.SetActive(true);
        foreach (GameObject obj in instructionScreens)
            obj.SetActive(false);
        instructionScreens[0].SetActive(true);
    }

    //next instruction page
    public void NextInstruction()
    {
        for (int i = 0; i < instructionScreens.Length; i++)
        {
            if (instructionScreens[i].activeSelf)
            {
                instructionScreens[i].SetActive(false);

                if (i == instructionScreens.Length - 1)
                    instructions.SetActive(false);
                else
                    instructionScreens[i + 1].SetActive(true);

                return;
            }
        }
    }

    //enable/disable loading indicator
    public void Loading(int img, bool loading)
    {
        loadingImages[img].SetActive(loading);
    }

    public void PlaySong()
    {
        StartCoroutine(playSong());
    }

    private IEnumerator playSong()
    {
        audioSource.GetComponent<LoadSong>().SetNewSong();

        //wait until new song is loaded
        while (!audioSource.GetComponent<LoadSong>().setSongTime)
            yield return null;

        audioSource.GetComponent<AudioSource>().Play();
    }

    #region song select

    public void EnterSongSelect()
    {
        inSongSelect = true;
        InvokeRepeating(nameof(CheckSongSelectScroll), 0f, 1f);
    }

    public void LoadSongLength()
    {
        if (!gettingSongsLength)
            StartCoroutine(loadSongLength());
    }

    //load songs length in song select
    private IEnumerator loadSongLength()
    {
        gettingSongsLength = true;
        Debug.Log("loading songs length...");
        Loading(1, true);
        yield return null;

        if (SettingsManager.data.songData == null)
            SettingsManager.data.songData = new List<Song>();

        FileInfo[] fileinfo = dataDir.GetFiles();

        TextMeshProUGUI LoadingText = loadingImages[1].GetComponent<TextMeshProUGUI>();
        LoadingText.text = "Loading Songs...";

        SettingsManager.data.songData.Clear();

        float startTime = Time.time;

        WWW myClip;
        float songLength;
        for (int i = 0; i < newSongs.Count; i++)
        {
            while (duringPanelAnim || !inSongSelect)
                yield return null;

            LoadingText.text = "Loading Songs...\n\n\n\n " + (i + 1) + "/" + newSongs.Count;

            if (!fileinfo[i].FullName.Contains("#"))
            {
                myClip = new WWW("file:///" + fileinfo[i].FullName);

                while (!myClip.isDone)
                    yield return null;

                songLength = 0;
                try
                {
                    songLength = myClip.GetAudioClip(false, false).length;
                }
                catch (Exception ex)
                {
                    Debug.Log(ex);
                }

                newSongs[i].length = songLength;
            }

            if (((double)i % 20) == 0)
            {
                yield return null;
                //EditorUtility.UnloadUnusedAssetsImmediate();
                Resources.UnloadUnusedAssets();
                GC.Collect();
            }

            if (i == 100)
                Debug.Log(Time.time - startTime);
        }

        SettingsManager.data.songData = newSongs;
        Debug.Log(SettingsManager.data.songData.Count);

        Loading(1, false);
        setSongsLength = true;

        settingsManagerScript.Save();
        StartCoroutine(onSongSelectScroll());
    }

    //check if scrolling in song select menu
    private void CheckSongSelectScroll()
    {
        if (inSongSelect && songScrollViewY < (scrollViewContent.transform.localPosition.y - 60) || songScrollViewY > (scrollViewContent.transform.localPosition.y + 60))
        {
            songScrollViewY = scrollViewContent.transform.localPosition.y;

            //check if need to load more songs
            if ((int)(scrollViewContent.transform.localPosition.y / 60) > (startSong + 50) ||
                (((int)(scrollViewContent.transform.localPosition.y / 60) < (startSong + 20)) && (startSong != 0)))
                StartCoroutine(onSongSelectScroll());
        }
    }

    //generate new song buttons when scrolling in song select menu
    private IEnumerator onSongSelectScroll()
    {
        //check if searching for song
        if (!songSearchInput.transform.Find("Text").GetComponent<Text>().text.Equals(""))
            yield break;

        Debug.Log("loading songs...");
        Loading(1, true);
        loadingImages[1].GetComponent<TextMeshProUGUI>().text = "Loading Songs...";
        yield return null;

        float scrollPos = scrollViewContent.transform.localPosition.y;
        startSong = (int)scrollPos / 60;

        FileInfo[] fileinfo = dataDir.GetFiles();

        //decide how many songs to load, if at the end of song list or in song select menu
        int activeButtons;
        if (songScrollBar.GetComponent<Scrollbar>().value == 0 && fileinfo.Length >= 12)
            activeButtons = 12;
        else if (fileinfo.Length >= 100)
            activeButtons = 100;
        else
            activeButtons = fileinfo.Length;

        //dont load songs during menu enter animation upon launching the game
        if (scrollViewContent.transform.childCount == 0)
            yield return new WaitForSeconds(1f);

        //12 songs visible in a page, without overhead for scrolling
        for (int i = 0; i < activeButtons; i++)
        {
            //check is song button already exists
            bool exists = false;

            if (scrollViewContent.transform.Find(newSongs[startSong + i].name) != null)
                exists = true;

            yield return null;

            if (!exists)
            {
                GameObject newSong = Instantiate(songTemplate, scrollViewContent.transform, false);
                newSong.name = newSongs[startSong + i].name;
                newSong.transform.GetChild(0).GetComponent<Text>().text = newSong.name.Substring(0, newSong.name.Length - 4);
                newSong.transform.localPosition = new Vector2(newSong.transform.localPosition.x, newSong.transform.localPosition.y - 60 * (startSong + i));

                yield return null;

                //get song rank
                if (SettingsManager.data.songs != null)
                {
                    foreach (Song song in SettingsManager.data.songs)
                    {
                        if (newSong == null)
                            break;
                        else if (newSongs[startSong + i].name.Equals(song.name))
                        {
                            calculateRank(song, newSong.transform.GetChild(1).GetComponent<TextMeshProUGUI>());

                            break;
                        }
                    }
                }

                //get song length
                if (SettingsManager.data.songData != null)
                {
                    foreach (Song song in SettingsManager.data.songData)
                    {
                        if (newSong == null)
                            break;
                        else if (newSongs[startSong + i].name.Equals(song.name))
                        {
                            newSong.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = (Mathf.Floor(song.length / 60)).ToString("00") + ":"
                            + Mathf.RoundToInt(song.length % 60).ToString("00");

                            break;
                        }
                    }
                }
            }
            else if (setSongsLength)
            {
                //get song length
                if (SettingsManager.data.songData != null)
                {
                    foreach (Song song in SettingsManager.data.songData)
                    {
                        if (newSongs[startSong + i].name.Equals(song.name))
                        {
                            scrollViewContent.transform.GetChild(startSong + i).GetChild(2).GetComponent<TextMeshProUGUI>().text = (Mathf.Floor(song.length / 60)).ToString("00") + ":"
                            + Mathf.RoundToInt(song.length % 60).ToString("00");

                            break;
                        }
                    }
                }
            }

            yield return null;
        }

        Loading(1, false);
    }

    public void GetSongs()
    {
        StartCoroutine(getSongs());
    }

    private IEnumerator getSongs()
    {
        Loading(1, true);
        yield return null;

        TextMeshProUGUI LoadingText = loadingImages[1].GetComponent<TextMeshProUGUI>();
        LoadingText.text = "Loading Songs...";

        gettingSongs = true;

        for (int i = 0; i < scrollViewContent.transform.childCount; i++)
        {
            Destroy(scrollViewContent.transform.GetChild(i).gameObject);
        }

        path = SettingsManager.data.musicPath;
        dataDir = new System.IO.DirectoryInfo(path);
        FileInfo[] fileinfo = dataDir.GetFiles();

        if (!dataDir.Exists)
        {
            songFolderError.SetActive(true);
            updateCurrentSong();
        }
        else if (fileinfo.Length == 0)
        {
            settingsManagerScript.CheckNewSongs();
        }
        else
        {
            scrollViewContent.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 60 * fileinfo.Length);
            newSongs.Clear();
            for (int i = 0; i < fileinfo.Length; i++)
            {
                LoadingText.text = "Loading Songs...\n\n\n\n " + (i + 1) + "/" + fileinfo.Length;

                string name = fileinfo[i].Name;
                Song song = new Song();
                song.name = name;
                newSongs.Add(song);

                if (inSongSelect)
                {
                    if (((double)i % 20) == 0)
                        yield return null;
                }
                else
                {
                    if (((double)i % 10) == 0)
                        yield return null;
                }
            }
            settingsManagerScript.CheckNewSongs();

            yield return null;

            //generate first screen song buttons
            StartCoroutine(onSongSelectScroll());
        }

        gettingSongs = false;
    }

    public void SearchSong()
    {
        StartCoroutine(searchSong());
    }

    private IEnumerator searchSong()
    {
        Loading(1, true);
        yield return null;

        string songSearch = songSearchInput.transform.Find("Text").GetComponent<Text>().text;
        scrollViewScrollbar.GetComponent<Scrollbar>().value = 1; //set scroll position to start
        int songPlace = 30;

        for (int i = 0; i < newSongs.Count; i++)
        {
            Loading(1, true);

            string title = newSongs[i].name;
            bool found = title.IndexOf(songSearch, StringComparison.OrdinalIgnoreCase) >= 0;

            if (songSearch.Equals(""))
                found = true;
            if (found)
                songPlace -= 60;

            if (scrollViewContent.transform.Find(title) != null)
            {
                scrollViewContent.transform.Find(title).GetComponent<RectTransform>().anchoredPosition = new Vector2(0, songPlace);
                scrollViewContent.transform.Find(title).gameObject.SetActive(found);
            }
            else if (found)
            {
                GameObject newSong = Instantiate(songTemplate, scrollViewContent.transform, false);
                newSong.name = title;
                newSong.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, songPlace);
                newSong.transform.GetChild(0).GetComponent<Text>().text = newSong.name.Substring(0, newSong.name.Length - 4);

                //get song rank
                if (SettingsManager.data.songs != null)
                {
                    foreach (Song song in SettingsManager.data.songs)
                    {
                        if (newSongs[i].name.Equals(song.name))
                        {
                            calculateRank(song, newSong.transform.GetChild(1).GetComponent<TextMeshProUGUI>());

                            break;
                        }
                    }
                }
            }

            if (((double)i % 100) == 0)
                yield return null;
        }

        Loading(1, false);
    }

    public void SelectSong()
    {
        StartCoroutine(selectSong());
    }

    //open/close song select screen
    private IEnumerator selectSong()
    {
        Loading(0, true);
        Loading(2, true);
        yield return null;

        settingsManagerScript.newHighscoreReached = false;

        //check if opening song list menu and its not the first time
        bool reAnimateSongs = false;
        if (!songListCanvas.gameObject.activeSelf && firstSongListAnimPlayed)
        {
            reAnimateSongs = true;
        }

        ChangeCanvas(mainCanvas, songListCanvas);
        yield return null;

        //animate song list again
        if (reAnimateSongs)
        {
            for (int i = 0; i < scrollViewContent.transform.childCount; i++)
            {
                if (scrollViewContent.transform.GetChild(i).gameObject.activeSelf)
                    scrollViewContent.transform.GetChild(i).GetComponent<AnimInOrder>().ReAnimate();
            }
        }

        //move scroll position to the top
        scrollViewContent.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -600);

        try
        {
            if (!dataDir.GetFiles()[selectedSong].Name.Equals(selectedSongName))
                updateCurrentSong();
        }
        catch
        {
            settingsManagerScript.musicFolderError.SetActive(true);
        }

        firstSongListAnimPlayed = true;

        Loading(0, false);
        Loading(2, false);
    }

    public void ShuffleSong()
    {
        selectedSong = UnityEngine.Random.Range(0, dataDir.GetFiles().Length);
        Debug.Log(selectedSong);

        SelectSong();
        PlaySong();
    }

    #endregion song select

    public void updateCurrentSong()
    {
        Loading(3, true);

        try
        {
            path = SettingsManager.data.musicPath;
            dataDir = new System.IO.DirectoryInfo(path);
            selectedSongName = dataDir.GetFiles()[selectedSong].Name;
            songName.GetComponent<TextMeshProUGUI>().text = selectedSongName.Substring(0, selectedSongName.Length - 4);
        }
        catch
        {
            selectedSongName = "Please Select Song";
            songName.GetComponent<TextMeshProUGUI>().text = selectedSongName;
        }
        songNameBackground.GetComponent<RectTransform>().sizeDelta = new Vector2(38 * songName.GetComponent<TextMeshProUGUI>().text.Length, 100);

        updateScore = true;
    }

    //update current song highscore details in menu
    private IEnumerator updateHighscore()
    {
        bool setHighscore = false;

        int n = 0;
        if (SettingsManager.data.songs != null)
        {
            foreach (Song song in SettingsManager.data.songs)
            {
                Loading(3, true);
                Loading(4, true);

                n++;

                //highscore exists
                if (song.name.Equals(selectedSongName))
                {
                    currentHighscore = song.score;

                    highscoreInfo[0].text = song.score.ToString();
                    highscoreInfo[1].text = "Notes - " + song.notesHit.ToString() + "/" + song.maxNotes.ToString();
                    highscoreInfo[2].text = "Combo - x" + song.maxCombo.ToString();
                    string diff;
                    switch (song.difficulty)
                    {
                        case Difficulty.Medium:
                            diff = "Medium";
                            break;

                        case Difficulty.Hard:
                            diff = "Hard";
                            break;

                        default:
                            diff = "Easy";
                            break;
                    }
                    highscoreInfo[3].text = "Difficulty - " + diff;

                    calculateRank(song, highscoreInfo[4]);

                    setHighscore = true;
                    break;
                }

                if (((double)n % 50) == 0)
                    yield return null;
            }
        }

        //song score not set yet
        if (!setHighscore)
        {
            currentHighscore = 0;

            highscoreInfo[0].text = "0";
            highscoreInfo[1].text = "Notes - 0/0";
            highscoreInfo[2].text = "Combo - x0";
            highscoreInfo[3].text = "Difficulty - Easy";
            highscoreInfo[4].text = "D";
            highscoreInfo[4].color = new Color32(255, 0, 0, 255);
        }

        Loading(3, false);
        Loading(4, false);

        settingsManagerScript.PlayHighscoreAnim();
    }

    //calculate rating and rank based on score
    private void calculateRank(Song song, TextMeshProUGUI rankLetterText)
    {
        //calculate song rating if its not saved
        if (song.rating == 0 && song.score != 0)
        {
            double maxScore = 0;
            for (int n = 0; n < song.maxNotes; n++) //roughly calculate maximum achievable score
                maxScore += (1 + (0.1 * n)) * 100 * ((song.difficulty / 2) + 1);
            Debug.Log("score: " + (song.score * ((double)song.maxNotes / 200)) + "/" + maxScore);
            double rating = (song.score * ((double)song.maxNotes / 200)) / maxScore; //change rating based on maximum notes in song
            Debug.Log(rating);
            song.rating = rating;
            settingsManagerScript.Save();
        }

        //set rank letter
        if (song.rating >= 0.85)
        {
            rankLetterText.text = "S";
            rankLetterText.color = new Color32(255, 255, 0, 255); //yellow
        }
        else if (song.rating >= 0.7)
        {
            rankLetterText.text = "A";
            rankLetterText.color = new Color32(0, 255, 0, 255); //green
        }
        else if (song.rating >= 0.55)
        {
            rankLetterText.text = "B";
            rankLetterText.color = new Color32(0, 50, 255, 255); //blue
        }
        else if (song.rating >= 0.4)
        {
            rankLetterText.text = "C";
            rankLetterText.color = new Color32(255, 0, 255, 255); //pink
        }
        else if (song.rating > 0)
        {
            rankLetterText.text = "D";
            rankLetterText.color = new Color32(255, 0, 0, 255); //red
        }
    }

    public void StartGame()
    {
        if (!selectedSongName.Equals("Please Select Song"))
            StartCoroutine(startGame());
    }

    private IEnumerator startGame()
    {
        Loading(0, true);
        yield return null;

        SceneManager.LoadScene(1);
    }
}