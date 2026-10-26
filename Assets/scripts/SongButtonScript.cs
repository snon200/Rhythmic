using UnityEngine;
using UnityEngine.UI;

public class SongButtonScript : MonoBehaviour
{
    private MenuScript menuScript;
    private GameObject searchText;

    private void Awake()
    {
        menuScript = GameObject.Find("Main Camera").GetComponent<MenuScript>();
        searchText = menuScript.songSearchInput.transform.Find("Text").gameObject;
    }

    private void Start() => InvokeRepeating(nameof(CheckIfDelete), 0f, 1f);

    //clicked on song button
    public void ChooseSong()
    {
        //MenuScript.selectedSong = transform.GetSiblingIndex();
        //Debug.Log(MenuScript.selectedSong);

        for (int i = 0; i < menuScript.newSongs.Count; i++)
        {
            if (gameObject.name.Equals(menuScript.newSongs[i].name))
            {
                MenuScript.selectedSong = i;
                break;
            }
        }
        Debug.Log(MenuScript.selectedSong);

        menuScript.SelectSong();
        menuScript.PlaySong();
    }

    //check if gameobject is far enough from current scroll position to delete
    private void CheckIfDelete()
    {
        float currObj = -(transform.localPosition.y + 30) / 60;
        int startObj = (int)transform.parent.localPosition.y / 60;
        
        if ((currObj < startObj - 100 || currObj > startObj + 150) && searchText.GetComponent<Text>().text.Equals(""))
        {
            //Debug.Log((startObj - 100) + " , " + currObj + " , " + (startObj + 150));
            Destroy(gameObject);
        }
    }
}