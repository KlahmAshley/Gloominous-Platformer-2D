using DLLTimer;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Timeline.DirectorControlPlayable;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] private GameObject menu;
    public bool isGameOver = false; //dead
    public bool isGamePaused = false; //game paused state
    public bool MainMenu = true; //disable controls when in main menu
    Timer timer = new Timer();
    public float timeRemaining;
    public InputAction pause;

    void Start()
    {
        timer.TimesUp += TimerRanOut;
        timer.StartTimer(30);
        pause = inputActions.FindAction("PlayerAction/Pause");
        pause.performed += PauseGame;
        pause.Enable();
    }

    private void OnEnable()
    {
        pause.Enable();
        pause.performed += PauseGame;
    }

    private void OnDisable()
    {
        pause.Disable();
        pause.performed -= PauseGame;
    }

    void OnLevelWasLoaded()
    {
        timer.StartTimer(30);
        foreach (GameObject obj in GameObject.FindObjectsByType<GameObject>(FindObjectsInactive.Include ,FindObjectsSortMode.None))
        {
            if (obj.name == "Menu")
            {
                menu = obj;
                break;
            }
        }

    }

    void TimerRanOut()
    {
        FindFirstObjectByType<PlayerMovement>().GetComponent<PlayerMovement>().Die();
    }

    void Update()
    {
        timeRemaining = timer.ReduceTimer(Time.deltaTime);
    }

    public void OrbCollected()
    {
        timer.RaiseTimer(10.0f);
    }

    public void PauseGame(InputAction.CallbackContext ctx)
    {
        if (!isGamePaused)
        {
            isGamePaused = true;
            menu.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            isGamePaused = false;
            menu.SetActive(false);
            Time.timeScale = 1;
        }
        Debug.Log("working");
    }

}
