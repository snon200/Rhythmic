using System.Collections;
using UnityEngine;

public class NoteScript : MonoBehaviour
{
    [HideInInspector] public bool hit = false;

    [SerializeField] private bool moveVertical = false;
    [Range(0, 1)][SerializeField] private float dissolveSpeed;

    private float spawnTime;
    private Vector2 spawnPos;
    private float moveVerticalAmount;
    private float moveVerticalTime;
    private Renderer rendererComponent;
    private float dissolveAmount;

    private void Awake() => rendererComponent = GetComponent<Renderer>();

    private void Start()
    {
        spawnPos = transform.localPosition;
        spawnTime = Time.time;

        //if note moves vertically
        if (moveVertical)
        {
            //set note vertical movement speed based on difficulty
            moveVerticalAmount = DifficultySettings.noteVerticalMoveAmount[Difficulty.currDiff];
            moveVerticalTime = 0.5f / moveVerticalAmount;

            //random between note moving up or down on start
            System.Random rnd = new System.Random();
            if (rnd.Next(2) == 0)
                StartCoroutine(MoveUp());
            else
                StartCoroutine(MoveDown());
        }
    }

    private void Update()
    {
        //move note horizontally, movement speed based on difficulty
        transform.localPosition = new Vector2(transform.localPosition.x - (DifficultySettings.movingSpeed[Difficulty.currDiff] * Time.deltaTime), transform.localPosition.y);
        
        //destroy note if its out of the map
        if (Time.time > (spawnTime + 2) && !GetComponent<Renderer>().isVisible)
            Destroy(gameObject);
    }

    //move note up
    private IEnumerator MoveUp()
    {
        float targetYPos = spawnPos.y + moveVerticalAmount;

        float startTime = 0f;
        while (moveVerticalTime > startTime)
        {
            startTime += Time.deltaTime;
            transform.position = Vector3.Lerp(transform.localPosition, new Vector2(transform.localPosition.x, targetYPos), startTime / moveVerticalTime);

            yield return null;
        }

        StartCoroutine(MoveDown());
    }

    //move note down
    private IEnumerator MoveDown()
    {
        float targetYPos = spawnPos.y - moveVerticalAmount;
        if (targetYPos < -0.5f)
            targetYPos = -0.5f;

        float startTime = 0f;
        while (moveVerticalTime > startTime)
        {
            startTime += Time.deltaTime;
            transform.position = Vector3.Lerp(transform.localPosition, new Vector2(transform.localPosition.x, targetYPos), startTime / moveVerticalTime);

            yield return null;
        }

        StartCoroutine(MoveUp());
    }

    public void Dissolve()
    {
        hit = true;
        dissolveAmount = 0.1f;
        StartCoroutine(dissolve());
    }

    private IEnumerator dissolve()
    {
        dissolveAmount += dissolveSpeed;
        rendererComponent.material.SetFloat("_Level", dissolveAmount);

        yield return new WaitForSeconds(0.1f);

        if (dissolveAmount < 1)
            StartCoroutine(dissolve());
        else
            Destroy(gameObject);
    }
}