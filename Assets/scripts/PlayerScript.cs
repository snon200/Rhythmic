using System;
using System.Collections;
using TMPro;
using UnityEngine;

[Serializable]
public struct AnimationState
{
    public Sprite animationSprite;
    public Vector2 hitboxSize;
    public Vector2 hitboxPos;
    public Vector2 particlesPos;
    public float gravity;
}

public class PlayerScript : MonoBehaviour
{
    #region variables

    [SerializeField] private AudioClip passClip;
    [SerializeField] private AudioClip failClip;
    [SerializeField] private AudioClip comboClip;
    [SerializeField] private AudioClip highscoreClip;
    [SerializeField] private AnimationClip comboNewAnim;
    [SerializeField] private AnimationClip comboFailAnim;
    [SerializeField] private Animation backgroundAnimation;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI multiplierText;
    [SerializeField] private ParticleSystem comboParticleSystem;
    [SerializeField] private ParticleSystem highscoreParticleSystem;
    [SerializeField] private FloorColor floorColor;
    [SerializeField] private RectTransform healthMeter;
    [SerializeField] private GameObject pointParticles;
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private GameObject musicSource;
    [SerializeField] private GameObject pointsPopUp;
    
    [SerializeField] private float jumpHeight; //maximum height of the jump
    [SerializeField] private float jumpTime; //duration of the jump
    [SerializeField] private AnimationState[] animationStates;
    
    public static int notesHit;
    public static int highestCombo;

    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider2D;
    private Transform trailParticleSystem;
    private Rigidbody2D rigidbody2DComponent;

    private enum animState { Default, Crouch };
    private animState currAnimState = animState.Default;

    private int jumps;
    private float lastJump = 0f;
    private double multiplier = 1;
    private int maxHP;
    private int currentHP;
    private float hpRegenDelay;
    private float lastDamageTime = 0;
    private bool newHighscoreReached = false;

    #endregion variables

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        trailParticleSystem = transform.GetChild(0);
        rigidbody2DComponent = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        notesHit = 0;
        highestCombo = 0;

        audioSource.volume = SettingsManager.data.sfxVolume;

        SetTrailParticles();

        jumpTime = DifficultySettings.noteSpawnDelay[Difficulty.currDiff];
        maxHP = DifficultySettings.playerHP[Difficulty.currDiff];
        currentHP = maxHP;
        hpRegenDelay = DifficultySettings.playerHPRegenTime[Difficulty.currDiff];

        StartCoroutine(HealthRegen());
    }

    private void Update()
    {
        //detect input on PC
        if (Application.platform != RuntimePlatform.Android)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
                Jump();
            if (Input.GetKeyUp(KeyCode.UpArrow))
                EndJump();
            if (Input.GetKeyDown(KeyCode.DownArrow))
                Crouch();
            if (Input.GetKeyUp(KeyCode.DownArrow))
                EndCrouch();
        }
    }

    //set player trail properties based on difficulty
    private void SetTrailParticles()
    {
        ParticleSystem particleSystem = trailParticleSystem.GetComponent<ParticleSystem>();
        var em = particleSystem.emission;
        em.rateOverTime = DifficultySettings.playerTrailParticles[Difficulty.currDiff];
        var vel = particleSystem.velocityOverLifetime;
        vel.xMultiplier = DifficultySettings.playerTrailVelocity[Difficulty.currDiff];
        ParticleSystem.MainModule psmain = particleSystem.main;
        psmain.startLifetime = new ParticleSystem.MinMaxCurve(DifficultySettings.playerTrailLifetime[Difficulty.currDiff], DifficultySettings.playerTrailLifetime[Difficulty.currDiff]);
    }

    #region movement

    private void ChangeAnimationState()
    {
        spriteRenderer.sprite = animationStates[(int)currAnimState].animationSprite;
        boxCollider2D.size = animationStates[(int)currAnimState].hitboxSize;
        boxCollider2D.offset = animationStates[(int)currAnimState].hitboxPos;
        trailParticleSystem.localPosition = animationStates[(int)currAnimState].particlesPos;
        rigidbody2DComponent.gravityScale = animationStates[(int)currAnimState].gravity;
    }

    //jump button UP
    public void EndJump()
    {
    }

    //jump button DOWN
    public void Jump()
    {
        if (jumps > 0)
        {
            currAnimState = animState.Default;
            ChangeAnimationState();
            StartCoroutine(MoveUp(new Vector3(transform.position.x, transform.position.y + jumpHeight, transform.position.z), jumpTime));
            jumps--;
        }
        else
            lastJump = Time.time;
    }

    //crouch button UP
    public void EndCrouch()
    {
        currAnimState = animState.Default;
        ChangeAnimationState();
    }

    //crouch button DOWN
    public void Crouch()
    {
        currAnimState = animState.Crouch;
        ChangeAnimationState();
    }

    private IEnumerator MoveUp(Vector3 target, float overTime)
    {
        float startTime = 0f;
        while (overTime > startTime)
        {
            startTime += Time.deltaTime;
            transform.position = Vector3.Lerp(transform.position, target, Mathf.Sin((startTime / overTime) * Mathf.PI * (3f / jumpHeight)));

            yield return null;
        }
    }

    #endregion movement

    #region health

    private IEnumerator HealthRegen()
    {
        //regen 1 hp every 10 seconds of not taking damage
        if (Time.time >= lastDamageTime + hpRegenDelay && currentHP < maxHP)
        {
            ChangeHP(1);

            yield return new WaitForSeconds(hpRegenDelay);
        }
        else
        {
            yield return new WaitForSeconds(1f);
        }

        StartCoroutine(HealthRegen());
    }

    //change current health by amount
    private void ChangeHP(int hp)
    {
        if (Time.time > lastDamageTime + 2f) //if not invulnerable
        {
            lastDamageTime = Time.time;
            currentHP += hp;

            //set health meter length based on remaining hp
            healthMeter.sizeDelta = new Vector2((1500 / maxHP) * currentHP, 10);
        }

        if (currentHP == 0) //player lost
            PlayMusic.failed = true;
        else if (hp < 0) //player took damage
            StartCoroutine(Invulnerability());
    }

    //animate invulnerability
    private IEnumerator Invulnerability()
    {
        while (lastDamageTime + 2f >= Time.time)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
        }

        spriteRenderer.enabled = true;
    }

    #endregion health

    #region collision

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("Note") || collision.gameObject.tag.Equals("Floor"))
        {
            jumps = 2;

            if (Time.time <= (lastJump + 0.2f))
                Jump();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //score point
        if (jumps < 2 && (collision.gameObject.tag.Equals("Point") || collision.gameObject.tag.Equals("Point2") || collision.gameObject.tag.Equals("Point3")))
        {
            //hit note for the first time
            if (!collision.transform.parent.GetComponent<NoteScript>().hit)
            {
                notesHit++; //count number of notes hit
                collision.transform.parent.GetComponent<NoteScript>().Dissolve(); //set note state as hit
            }

            //update combo text
            multiplierText.text = "X" + ((multiplier * 10) - 9).ToString("F0");
            if ((int)((multiplier * 10) - 9) > highestCombo)
                highestCombo = (int)((multiplier * 10) - 9);

            //play note hit sound
            audioSource.clip = passClip;
            audioSource.pitch = 1 + UnityEngine.Random.Range(-0.1f, 0.2f);
            audioSource.Play();

            //instantiate note hit particles
            GameObject particles = Instantiate(pointParticles, collision.gameObject.transform);
            particles.GetComponent<ParticleSystem>().startColor = collision.transform.GetComponent<SpriteRenderer>().color;

            //set amount of points recieved based on type of note hit
            double points = 100;
            switch (collision.gameObject.tag)
            {
                case "Point":
                    points = 100 * multiplier * ((Difficulty.currDiff / 2) + 1);
                    break;

                case "Point2":
                    points = 200 * multiplier * ((Difficulty.currDiff / 2) + 1);
                    break;

                case "Point3":
                    points = 300 * multiplier * ((Difficulty.currDiff / 2) + 1);
                    break;
            }

            //update score text
            scoreText.text = (int.Parse(scoreText.text) + (int)points).ToString();

            //instantiate points text popup
            GameObject newPoints = Instantiate(pointsPopUp, canvas.transform);
            newPoints.GetComponent<TextMeshProUGUI>().text = "+" + (int)points;

            //update score multiplier
            multiplier += 0.1;

            //reached multiples of 10 combo
            if (int.Parse(multiplierText.text.Substring(1, multiplierText.text.Length - 1)) % 10 == 0)
            {
                comboParticleSystem.Play();
                audioSource.clip = comboClip;
                audioSource.pitch = 1;
                audioSource.Play();
                multiplierText.GetComponent<Animation>().clip = comboNewAnim;
                multiplierText.GetComponent<Animation>().Play();
            }

            //reached new highscore
            if(MenuScript.currentHighscore != 0 && MenuScript.currentHighscore < int.Parse(scoreText.text) && !newHighscoreReached)
            {
                newHighscoreReached = true;
                highscoreParticleSystem.Play();
                audioSource.clip = highscoreClip;
                audioSource.pitch = 1;
                audioSource.Play();
                scoreText.GetComponent<Animation>().Play();
            }

            //play background and floor animations
            backgroundAnimation.Play();
            floorColor.OnBeat();
        }

        //hit obstacle
        if (collision.gameObject.tag.Equals("Obstacle"))
        {
            multiplier = 1;
            multiplierText.text = "X" + ((multiplier * 10) - 10).ToString("F0");
            multiplierText.GetComponent<Animation>().clip = comboFailAnim;
            multiplierText.GetComponent<Animation>().Play();
            audioSource.clip = failClip;
            audioSource.pitch = 1;
            audioSource.Play();

            GameObject newPoints = Instantiate(pointsPopUp, canvas.transform);
            newPoints.GetComponent<TextMeshProUGUI>().text = "X";
            newPoints.GetComponent<TextMeshProUGUI>().color = new Color32(255, 0, 0, 255);
            newPoints.GetComponent<TextMeshProUGUI>().fontSize = 170;

            mainCamera.GetComponent<CameraShake>().shakeDuration = 0.1f;

            ChangeHP(-1); //take damage
        }
    }

    #endregion collision

    //display fps for debugging
    private void OnGUI()
    {
        if (Debug.isDebugBuild)
        {
            GUIStyle guiStyle = new GUIStyle();
            guiStyle.fontSize = 50;
            GUI.Label(new Rect(500, 100, 100, 100), ((int)(1.0f / Time.smoothDeltaTime)).ToString(), guiStyle);
        }
    }
}