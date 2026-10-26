using Firebase;
using Firebase.Database;
using Firebase.Unity.Editor;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class User
{
    public string username;
    public int score;

    public User(string username, int score)
    {
        this.username = username;
        this.score = score;
    }
}

public class Leaderboard : MonoBehaviour
{
    public GameObject scrollViewContent;
    public DataSnapshot lastSnapshot;

    [SerializeField] private GameObject scoreTemplate;

    private int myScore = 0;
    private string myID = "";
    private bool loaded = false;

    private void Start()
    {
        if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            FirebaseApp.DefaultInstance.SetEditorDatabaseUrl("https://rhythmic-c2dd5.firebaseio.com/");
            if (FirebaseApp.DefaultInstance.Options.DatabaseUrl != null)
                FirebaseApp.DefaultInstance.SetEditorDatabaseUrl(FirebaseApp.DefaultInstance.Options.DatabaseUrl);
        }

        LoadScores();
    }

    public void LoadScores()
    {
        FirebaseDatabase.DefaultInstance
      .GetReference("Users").OrderByChild("score") //sort users by score (ascending)
      .GetValueAsync().ContinueWith(task =>
      {
          if (task.IsFaulted)
          {
              Debug.LogError("error loading scores");
          }
          else
          {
              try
              {
                  DataSnapshot snapshot = task.Result;
                  DoOnMainThread.ExecuteOnMainThread.Enqueue(() => { StartCoroutine(loadScores(snapshot)); });
              }
              catch (Exception ex)
              {
                  Debug.Log(ex);
              }
          }
      });
    }

    private IEnumerator loadScores(DataSnapshot snapshot)
    {
        GetComponent<MenuScript>().Loading(4, true);
        yield return null;

        lastSnapshot = snapshot;

        for (int n = 0; n < scrollViewContent.transform.childCount; n++)
        {
            Destroy(scrollViewContent.transform.GetChild(n).gameObject);
        }

        //reverse users to descending order
        DataSnapshot[] users = new DataSnapshot[snapshot.ChildrenCount];
        int a = 0;
        foreach (DataSnapshot user in snapshot.Children)
        {
            users[a] = user;
            a++;
        }
        Array.Reverse(users);

        int i = 0;
        foreach (DataSnapshot user in users)
        {
            i++;
            GameObject newScore = Instantiate(scoreTemplate, scrollViewContent.transform, false);
            newScore.GetComponent<Text>().text = i + ") " + user.Child("username").Value + " - " + user.Child("score").Value;
            newScore.transform.localPosition = new Vector2(newScore.transform.localPosition.x, newScore.transform.localPosition.y - 5 - 65 * (i - 1));

            //make first place score bigger
            if (i == 1)
            {
                newScore.transform.localScale = new Vector2(1.2f, 1.2f);
                newScore.transform.localPosition = new Vector2(newScore.transform.localPosition.x + 90, newScore.transform.localPosition.y + 5);
            }

            //current user
            if (user.Child("username").Value.Equals(PlayerPrefs.GetString("username")))
            {
                //scrollViewContent.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector2(500, -60 * (i - 1));
                newScore.GetComponent<Text>().color = new Color32(255, 67, 86, 255);
                newScore.GetComponent<Text>().fontStyle = FontStyle.Bold;
                myID = user.Key;
            }

            if (((double)i % 10) == 0)
                yield return null;
        }

        Debug.Log("users: " + i);
        loaded = true;

        GetComponent<MenuScript>().Loading(4, false);
    }

    public void SaveScore()
    {
        StartCoroutine(saveScore());
    }

    private IEnumerator saveScore()
    {
        GetComponent<MenuScript>().Loading(5, true);
        yield return null;

        myScore = 0;
        Debug.Log("SettingsManager.data.songs is null: " + SettingsManager.data.songs == null);
        if (SettingsManager.data.songs != null)
        {
            Debug.Log("SettingsManager.data.songs.Count: " + SettingsManager.data.songs.Count);
            for (int i = 0; i < SettingsManager.data.songs.Count; i++)
            {
                myScore += SettingsManager.data.songs[i].score;

                if (((double)i % 10) == 0)
                    yield return null;
            }
            Debug.Log("myScore: " + myScore);
        }
        yield return null;
        
        if (myScore != 0)
        {
            DatabaseReference dbRef = FirebaseDatabase.DefaultInstance.RootReference;

            while (!loaded)
                yield return null;

            Debug.Log("myID: " + myID);

            if (myID.Equals("") || myID == null) //new user
            {
                Debug.Log("open new user");
                User user = new User(PlayerPrefs.GetString("username"), myScore);
                string json = JsonUtility.ToJson(user);
                dbRef.Child("Users").Push().SetRawJsonValueAsync(json);
            }
            else //user already exists
            {
                Dictionary<string, object> newUser = new Dictionary<string, object>
                {
                    ["username"] = PlayerPrefs.GetString("username"),
                    ["score"] = myScore
                };
                dbRef.Child("Users").Child(myID).UpdateChildrenAsync(newUser);
            }
        }

        GetComponent<MenuScript>().Loading(5, false);

        LoadScores();
    }
}