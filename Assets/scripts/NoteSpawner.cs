using System;
using UnityEngine;

[Serializable]
public struct Obstacle
{
    public GameObject obstaclePrefab;
    public Vector2 obstacleSpawnPoint;
}

[Serializable]
public struct Note
{
    public GameObject notePrefab;
    public Vector2 noteSpawnPoint;
    public int noteType;
}

public class NoteSpawner : MonoBehaviour
{
    [SerializeField] private Note[] notes;
    [SerializeField] private Obstacle[] obstacles;
    [SerializeField] private GameObject[] buttons;

    public static int notesSpawned;

    private float lastNoteTime = 0;
    private float lastObstacleTime = 0;
    private float[] prevScale = { 0, 0, 0, 0 };
    private int lastNoteType = 1;
    private int lastObstacleType = 0;
    private GameObject lastObstacle;

    private void Start() => notesSpawned = 0;

    private void Update()
    {
        if (Time.time >= (lastNoteTime + DifficultySettings.noteSpawnDelay[Difficulty.currDiff]) && SetGameBackground.set)
        {
            CheckNotes();

            if (PlayMusic.startTime == 0)
                PlayMusic.startTime = Time.time;
        }
    }

    //decide whether to spawn a note
    private void CheckNotes()
    {
        int newNote = 4;
        for (int i = 0; i < 4; i++)
        {
            if (AudioSpectrum.bandBuffer[i] >= (prevScale[i] * DifficultySettings.noteSpawnThreshold[Difficulty.currDiff]) && prevScale[i] != 0)
            {
                if (newNote == 4 || AudioSpectrum.bandBuffer[i] > AudioSpectrum.bandBuffer[newNote])
                {
                    newNote = i;
                }
            }

            prevScale[i] = AudioSpectrum.bandBuffer[i];
        }

        if (newNote != 4)
            SpawnNote(newNote);
        else if (Time.time >= lastNoteTime + 2f && Time.time >= lastObstacleTime + (DifficultySettings.noteSpawnDelay[Difficulty.currDiff] * 2f)) //spawn obstacle when there are no notes
            SpawnObstacle(1);
    }

    /*
     * 0 - lava
     * 1 - spike
     */

    private void SpawnObstacle(int type)
    {
        lastNoteType = type;
        lastObstacleTime = Time.time;
        lastObstacle = Instantiate(obstacles[type].obstaclePrefab);
        lastObstacle.transform.localPosition = obstacles[type].obstacleSpawnPoint;

        //change spike width based on difficulty
        if (type == 1)
            lastObstacle.transform.localScale = new Vector2(lastObstacle.transform.localScale.x * DifficultySettings.obstacleSizeMultiplier[Difficulty.currDiff], lastObstacle.transform.localScale.y);
    }

    /*
     * 0 - regular note
     * 1 - floating obstacle
     * 2,3 - floating regular note
     * 4 - floating upside-down note
     */

    private void SpawnNote(int type)
    {
        //spawn lava obstacle between 2 close notes
        //spawn upside-down note after floating obstacle
        if (lastNoteTime != 0f && type != 1 && lastNoteType != 4 &&
            Time.time <= (lastNoteTime + DifficultySettings.noteSpawnDelay[Difficulty.currDiff] + ((Difficulty.currDiff + 1) * 0.05f)))
        {
            if (lastNoteType != 1)
                SpawnObstacle(0);
            else
                type = 4;
        }

        //destroy spike obstacle if spawned before floating obstacle
        if ((type == 1 || type == 4) && lastObstacleType == 1 && Time.time <= (lastObstacleTime + DifficultySettings.noteSpawnDelay[Difficulty.currDiff] + ((Difficulty.currDiff + 1) * 0.05f)))
            Destroy(lastObstacle);

        //count number of notes spawned
        if (type != 1)
            notesSpawned++;

        GameObject newNote = Instantiate(notes[type].notePrefab);
        
        //randomize spawn height of floating objects based on difficulty
        if (type == 0)
            newNote.transform.localPosition = notes[type].noteSpawnPoint;
        else if (type == 1)
        {
            //spawn floating obstacle higher and smaller after floating note
            if ((lastNoteType == 2 || lastNoteType == 3) && Time.time <= (lastNoteTime + DifficultySettings.noteSpawnDelay[Difficulty.currDiff] + ((Difficulty.currDiff + 1) * 0.05f)))
            {
                newNote.transform.localPosition = new Vector2(notes[type].noteSpawnPoint.x,
                    notes[type].noteSpawnPoint.y + UnityEngine.Random.Range(DifficultySettings.obstacleMinHeight[Difficulty.currDiff], 0.5f) + DifficultySettings.obstacleSizeMultiplier[Difficulty.currDiff] / 2f);
                newNote.transform.localScale = new Vector2(newNote.transform.localScale.x * DifficultySettings.obstacleSizeMultiplier[Difficulty.currDiff] * 0.9f,
                                                        newNote.transform.localScale.y * DifficultySettings.obstacleSizeMultiplier[Difficulty.currDiff] * 0.9f);
            }
            else
            {
                newNote.transform.localPosition = new Vector2(notes[type].noteSpawnPoint.x,
                    notes[type].noteSpawnPoint.y + UnityEngine.Random.Range(DifficultySettings.obstacleMinHeight[Difficulty.currDiff], 0.5f));
                newNote.transform.localScale = new Vector2(newNote.transform.localScale.x * DifficultySettings.obstacleSizeMultiplier[Difficulty.currDiff],
                                                        newNote.transform.localScale.y * DifficultySettings.obstacleSizeMultiplier[Difficulty.currDiff]);
            }
        }
        else
            newNote.transform.localPosition = new Vector2(notes[type].noteSpawnPoint.x, notes[type].noteSpawnPoint.y + UnityEngine.Random.Range(0, DifficultySettings.noteMaxHeight[Difficulty.currDiff]));

        lastNoteType = type;
        lastNoteTime = Time.time;
    }
}