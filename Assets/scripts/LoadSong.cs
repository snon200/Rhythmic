using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;

public class LoadSong : MonoBehaviour
{
    public bool setSongTime = false;

    [SerializeField] private GameObject timeText;
    [SerializeField] private GameObject lengthMeter;
    [SerializeField] private bool setOnStart;

    private DirectoryInfo MusicFolder;
    private WWW myClip;
    private string myPath;
    private AudioSource audioSource;

    private void Awake() => audioSource = GetComponent<AudioSource>();

    private void Start()
    {
        if (setOnStart)
            SetNewSong();
    }

    private void Update()
    {
        if (audioSource.clip != null)
        {
            if (setOnStart)
            {
                //turn seconds to time (00:00 format)
                if (timeText != null)
                    timeText.GetComponent<TextMeshProUGUI>().text = (Mathf.Floor((audioSource.clip.length - audioSource.time) / 60)).ToString("00") + ":"
                        + Mathf.RoundToInt((audioSource.clip.length - audioSource.time) % 60).ToString("00");

                //set meter length relative to remaining song length
                if (lengthMeter != null)
                    lengthMeter.GetComponent<RectTransform>().sizeDelta = new Vector2((1500 / audioSource.clip.length) * (audioSource.clip.length - audioSource.time), 10);
            }
            else if (setSongTime)
            {
                //turn seconds to time (00:00 format)
                if (timeText != null && audioSource != null && audioSource.clip != null)
                    timeText.GetComponent<TextMeshProUGUI>().text = (Mathf.Floor((audioSource.clip.length - audioSource.time) / 60)).ToString("00") + ":"
                        + Mathf.RoundToInt((audioSource.clip.length - audioSource.time) % 60).ToString("00");

                setSongTime = false;
            }
        }
    }

    public void SetNewSong()
    {
        StartCoroutine(setNewSong());
    }

    private IEnumerator setNewSong()
    {
        myPath = SettingsManager.data.musicPath;
        MusicFolder = new System.IO.DirectoryInfo(myPath);
        myClip = new WWW("file:///" + MusicFolder.GetFiles()[MenuScript.selectedSong].FullName);

        while (!myClip.isDone)
            yield return null;

        Debug.Log(MusicFolder.GetFiles()[MenuScript.selectedSong].Name);
        audioSource.clip = myClip.GetAudioClip(false, false);

        setSongTime = true;
    }
}