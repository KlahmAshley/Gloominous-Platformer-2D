using System.Collections;
using TMPro;
using UnityEngine;
using System;

public class OrbCollision : Subject
{
   // private ParticleSpawner particleSpawner;
    private OrbFactory orbFactory;

    private ParticleObjectPoolALL particlePoolAll;

    public static event Action LevelOver;

    public SpriteRenderer PlayerSprite;

    public Color red = Color.red;
    public Color green = Color.green;   
    public Color blue = Color.blue; 

    public TMP_Text orbCounter;
    public int remainingOrbs = 8;
    public int collected = 0;

    public AudioSource orbPickupSound;

    public ParticleSystem normalP;
    public ParticleSystem redP;
    public ParticleSystem greenP;
    public ParticleSystem blueP;
    public GameObject currentP;

    public Color characterColor = Color.white;

    public Transform pTransform;

    private AshleyEnemy ashley;
    private IrisEnemy iris;
    private ZachEnemy zach;

    public bool IsEnemyReactionOn
    { 
        get; private set;
    }

    public int CurrentOrbs
    {
        get { return collected; }
    }

    private bool IsEnemyReactOn;
    private int reactAmount = 5;
   

    void Awake()
    {
        AudioManager audioManager = UnityEngine.Object.FindFirstObjectByType<AudioManager>().GetComponent<AudioManager>();
        orbPickupSound = audioManager.orbPickupSound;

        particlePoolAll = GetComponentInChildren<ParticleObjectPoolALL>();

        ParticlesALL currentP = particlePoolAll.SpawnNormal();
        currentP.transform.SetParent(pTransform);
        currentP.transform.localScale = Vector3.one;

        //  particleSpawner = GetComponent<ParticleSpawner>();

        //    currentP = Instantiate(normalP, pTransform.position, pTransform.rotation);
        //    currentP.transform.SetParent(pTransform);
        //   currentP.transform.localScale = Vector3.one;
    }

    void Start()
    {
        orbCounter.text = collected + "/" + remainingOrbs;
        StartEnemies();
    }
 
    private void OnTriggerEnter2D(Collider2D collision)
    {

        bool isOrb = false;
        if (collision.CompareTag("RedOrb"))
        {
            orbFactory = new RedOrbFactory();

            IOrb orb = orbFactory.ChangeOrb(red);

            orb.Collect(PlayerSprite, red);

            isOrb = true;

            //      currentP = particleSpawner.spawnParticle(redP, pTransform, currentP);
            //     currentP.transform.SetParent(pTransform);
            //     currentP.transform.localScale = Vector3.one;

            SetColour(Color.red);

        }
 

        else if (collision.CompareTag("BlueOrb"))
        {
            orbFactory = new BlueOrbFactory();

            IOrb orb = orbFactory.ChangeOrb(blue);

            orb.Collect(PlayerSprite, blue);

            isOrb = true;

            //      currentP = particleSpawner.spawnParticle(blueP, pTransform, currentP);
            //      currentP.transform.SetParent(pTransform);
            //      currentP.transform.localScale = Vector3.one;

            SetColour(Color.blue);
        }


        else if (collision.CompareTag("GreenOrb"))
        {
            orbFactory = new GreenOrbFactory();

            IOrb orb = orbFactory.ChangeOrb(green);

            orb.Collect(PlayerSprite, green);

            isOrb = true;

            //     currentP = particleSpawner.spawnParticle(greenP, pTransform, currentP);
            //    currentP.transform.SetParent(pTransform);
            //   currentP.transform.localScale = Vector3.one;

            SetColour(Color.green);


            StartCoroutine(ColourTime(5));
        }


        if (isOrb)
        {
            collision.gameObject.SetActive(false);

            AudioManager.Instance.PlaySound(orbPickupSound);

            collected++;

            orbCounter.text = collected + "/" + remainingOrbs;

            UnityEngine.Object.FindFirstObjectByType<GameManager>().GetComponent<GameManager>().OrbCollected();

            if (collected == reactAmount)
            {
                IsEnemyReactionOn = true;
                NotifyObservers();
            }
        }



        if (remainingOrbs == collected)
        {
            LevelOver?.Invoke();
            SceneChanger.Instance.SetSceneByName("Scene2");
        }
    }

    public void SetColour(Color colour)
    {
        ParticlesALL currentP = null;
        characterColor = colour;
        if (colour == Color.green)
        {
            currentP = particlePoolAll.SpawnGreen();
        }
        else if (colour == Color.blue)
        {
            currentP = particlePoolAll.SpawnBlue();
        }
        else if (colour == Color.red)
        {
            currentP = particlePoolAll.SpawnRed();
        }
        else if (colour == Color.white)
        {
            currentP = particlePoolAll.SpawnNormal();
            PlayerSprite.color = colour;
        }
        currentP.transform.SetParent(pTransform);
        currentP.transform.localScale = Vector3.one;
        StartCoroutine(ColourTime(5));
    }

    private IEnumerator ColourTime(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        particlePoolAll.SpawnNormal();
        //   currentP = particleSpawner.spawnParticle(normalP, pTransform, currentP);
        //  currentP.transform.SetParent(pTransform);
        //  currentP.transform.localScale = Vector3.one;

    }
    private void StartEnemies()
    {
        IsEnemyReactOn = true;
        ashley = (AshleyEnemy)FindObjectOfType(typeof(AshleyEnemy));
        iris = (IrisEnemy)FindObjectOfType(typeof(IrisEnemy));
        zach = (ZachEnemy)FindObjectOfType(typeof(ZachEnemy));

        Attach(ashley);
        Attach(iris);
        Attach(zach);

    }

    public void ToggleReact()
    {
        if (IsEnemyReactOn)
        {
            IsEnemyReactionOn = !IsEnemyReactionOn;
        }
        NotifyObservers();
    }

}




