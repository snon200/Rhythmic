using UnityEngine;

public class SwipeDetector : MonoBehaviour
{
    [SerializeField] private float swipeThreshold = 0.5f;

    private PlayerScript playerScript;
    private Vector2 fingerDown;
    private Vector2 fingerUp;
    private bool touched = false;
    private TouchPhase currTouchPhase;

    private void Awake() => playerScript = GetComponent<PlayerScript>();

    private void Update()
    {
        foreach (Touch touch in Input.touches)
        {
            switch (touch.phase)
            {
                //touched screen
                case TouchPhase.Began:
                    currTouchPhase = TouchPhase.Began;
                    touched = true;
                    fingerUp = touch.position;
                    fingerDown = touch.position;
                    break;

                //swiping started
                case TouchPhase.Moved:
                    currTouchPhase = TouchPhase.Moved;
                    fingerDown = touch.position;
                    CheckSwipe();
                    break;

                //swiping finished
                case TouchPhase.Ended:
                    currTouchPhase = TouchPhase.Ended;
                    fingerDown = touch.position;
                    playerScript.EndCrouch();
                    CheckSwipe();
                    break;
            }
        }
    }

    //check swipe direction
    private void CheckSwipe()
    {
        //if swiped vertically
        if (verticalMove() > swipeThreshold)
        {
            if (fingerDown.y - fingerUp.y > 0) //swiped UP
            {
                if (currTouchPhase == TouchPhase.Moved && touched)
                {
                    playerScript.Jump();
                    touched = false;
                }
                else if (currTouchPhase == TouchPhase.Ended)
                    playerScript.EndJump();
            }
            else if (fingerDown.y - fingerUp.y < 0) //swiped DOWN
            {
                if (currTouchPhase == TouchPhase.Moved)
                    playerScript.Crouch();
                else if (currTouchPhase == TouchPhase.Ended)
                    playerScript.EndCrouch();
            }
            fingerUp = fingerDown;
        }
    }

    private float verticalMove()
    {
        return Mathf.Abs(fingerDown.y - fingerUp.y);
    }
}