using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.IO;

namespace GracesGames.SimpleFileBrowser.Scripts.UI {

    public class FileButton : MonoBehaviour, IPointerClickHandler {

        // The file browser using this file button
        private FileBrowser _fileBrowser;

        // The path of the button
        private string _path = "";

        // Whether the button is interactable
        private bool _interactable;

        // click and double click variables
        private int _clickCount;
        private float _firstClickTime;
        private float _currentTime;
        // Change this constant to tweak the time between single and double clicks
        private const float DoubleClickInterval = 0.25f;

        // Set variables, called by UserInterface script
        public void Setup(FileBrowser fileBrowser, string path, bool interactable) {
            _fileBrowser = fileBrowser;
            _path = path;
            _interactable = interactable;
        }

        // When single clicked, call FileClick method
        // When double clicked, call FileClick and SelectFile method
        public void OnPointerClick(PointerEventData eventData) {
            //SettingsManager.data.backgroundIndex = transform.GetSiblingIndex();
            SettingsManager.data.backgroundPath = Path.GetDirectoryName(_path);

            DirectoryInfo imageFolder = new DirectoryInfo(Path.GetDirectoryName(_path));
            SettingsManager.newBackground = new WWW("file:///" + imageFolder.GetFiles()[transform.GetSiblingIndex()].FullName);
            SettingsManager.data.backgroundImage = imageFolder.GetFiles()[transform.GetSiblingIndex()].Name;
            Debug.Log("path: " + SettingsManager.data.backgroundPath + " , image: " + SettingsManager.data.backgroundImage);
            GameObject.Find("Main Camera").GetComponent<SettingsManager>().ChangeBackground();
            GameObject.Find("Background").GetComponentInChildren<SetGameBackground>().newBackground();
            _fileBrowser.CloseFileBrowser();

            if (_interactable) {
                _clickCount++;
            }
            
            if (_clickCount != 1) return;
            _firstClickTime = eventData.clickTime;
            _currentTime = _firstClickTime;
            StartCoroutine(ClickRoutine());
        }

        private IEnumerator ClickRoutine() {
            while (_clickCount != 0) {
                yield return new WaitForEndOfFrame();

                _currentTime += Time.deltaTime;

                if (!(_currentTime > _firstClickTime + DoubleClickInterval)) continue;
                if (_clickCount == 1) {
                    _fileBrowser.FileClick(_path);
                } else {
                    _fileBrowser.FileClick(_path);
                    _fileBrowser.SelectFile();
                }

                _clickCount = 0;
            }
        }
    }
}
