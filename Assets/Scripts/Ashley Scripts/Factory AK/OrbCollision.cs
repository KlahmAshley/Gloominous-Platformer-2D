using System.Collections;
using TMPro;
using UnityEngine;
using System;

public class OrbCollision : Subject
{

    public static event Action<String> OnColourChanged;
   // private ParticleSpawner particleSpawner;
    private OrbFactory orbFactory;

    private ParticleObjectPoolALL particlePoolAll;

    public static event Action LevelOver;
    public static event Action GameOver;

    public SpriteRenderer PlayerSprite;

    public Color red = Color.red;
    public Color green = Color.green;   
    public Color blue = Color.blue; 

    public TMP_Text orbCounter;
    public int remainingOrbs = 8;
    public int collected = 0;

    public AudioSource orbPickupSound;

    public GameObject normalP;
    public GameObject redP;
    public GameObject greenP;
    public GameObject blueP;
    public GameObject currentP;

    public Color characterColor = Color.white;

    public Transform pTransform;

    private AshleyEnemy[] ashley;
    private IrisEnemy[] iris;
    private ZachEnemy[] zach;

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

        //  particlePoolAll = GetComponentInChildren<ParticleObjectPoolALL>();

        //   ParticlesALL currentP = particlePoolAll.SpawnNormal();
        //   currentP.transform.SetParent(pTransform);
        //   currentP.transform.localScale = Vector3.one;

        ChangeParticles(normalP);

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
 

    private void ChangeParticles(GameObject changeP)
    {
        if (currentP != null)
        {
            currentP.SetActive(false);
        }
        if (changeP == redP)
        {
            characterColor = Color.red;
        }
        else if (changeP == greenP)
        {
            characterColor = Color.green;
        }
        else if (changeP == blueP)
        {
            characterColor = Color.blue;
        }
        currentP = changeP;
        currentP.SetActive(true);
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

            // SetColour(Color.red);

            ChangeParticles(redP);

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

            // SetColour(Color.blue);

            ChangeParticles(blueP);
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

            //  SetColour(Color.green);

            ChangeParticles(greenP);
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

            OnColourChanged?.Invoke(collision.tag.ToString());
        }



        if (remainingOrbs == collected)
        {
            LevelOver?.Invoke();
            if (SceneChanger.Instance.current_level == 3)
            {
                GameOver?.Invoke();
                SceneChanger.Instance.SetSceneByName("MainMenu");
            }
            else
            {
                SceneChanger.Instance.SetSceneByInt(SceneChanger.Instance.current_level + 1);
            }
        }
     
    }

    
    public void SetColour(Color colour)
    {
       // ParticlesALL currentP = null;
        characterColor = colour;
        if (colour == Color.green)
        {
            //  currentP = particlePoolAll.SpawnGreen();
            ChangeParticles(greenP);
        }
        else if (colour == Color.blue)
        {
            //  currentP = particlePoolAll.SpawnBlue();
            ChangeParticles(blueP);
        }
        else if (colour == Color.red)
        {
            ChangeParticles(redP);
            //  currentP = particlePoolAll.SpawnRed();
        }
        else if (colour == Color.white)
        {
            //  currentP = particlePoolAll.SpawnNormal();
            ChangeParticles(normalP);
            PlayerSprite.color = colour;
        }
      //  currentP.transform.SetParent(pTransform);
      //  currentP.transform.localScale = Vector3.one;
        StartCoroutine(ColourTime(5));
    }

    
    private IEnumerator ColourTime(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        ChangeParticles(normalP);
        //particlePoolAll.SpawnNormal();
        //   currentP = particleSpawner.spawnParticle(normalP, pTransform, currentP);
        //  currentP.transform.SetParent(pTransform);
        //  currentP.transform.localScale = Vector3.one;

    }
    
    private void StartEnemies()
    {
        IsEnemyReactOn = true;

        ashley = FindObjectsByType<AshleyEnemy>(FindObjectsSortMode.None);
        iris = FindObjectsByType<IrisEnemy>(FindObjectsSortMode.None);
        zach = FindObjectsByType<ZachEnemy>(FindObjectsSortMode.None);

        //ashley =(AshleyEnemy)FindObjectOfType(typeof(AshleyEnemy));
        // iris = (IrisEnemy)FindObjectOfType(typeof(IrisEnemy));
        // zach = (ZachEnemy)FindObjectOfType(typeof(ZachEnemy));

        foreach (AshleyEnemy e in ashley)
        {
            Attach(e);
        }
        foreach (IrisEnemy e in iris)
        {
            Attach(e);
        }
        foreach (ZachEnemy e in zach)
        {
            Attach(e);
        }

       // Attach(ashley);
       // Attach(iris);
       // Attach(zach);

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




