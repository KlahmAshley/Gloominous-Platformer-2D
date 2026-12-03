using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class InputReader : MonoBehaviour
{
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] GameObject player;
    [SerializeField] GameManager gameManager;
    public InputAction walkAction;
    public InputAction jumpAction;
    public InputAction shootAction;
    public InputRoot inputData { get; set; }
    public List<InputRoot> inputRecording = new List<InputRoot>();
    bool isPlayback;
    int frameCount = 0;

    private ICommandPlus jumpCommand = new JumpCommand();
    private ICommandPlus leftCommand = new MoveLeftCommand();
    private ICommandPlus rightCommand = new MoveRightCommand();
    private ICommandPlus nonCommand = new NonCommand();
    private ICommandPlus shootCommand = new ShootCommand();

    float fixedWalkInput;
    bool bufferedJump = false;
    bool bufferedShot = false;

    //private Dictionary<KeyCode, ICommandPlus> keyBindings = new Dictionary<KeyCode, ICommandPlus>();
    //private ICommand pauseCommand = new PauseCommand(gameManager);

    //private const string RebindsKey = "CommandInputRebinds";
    ////the depths I scoured to find this 
    //private InputActionRebindingExtensions.RebindingOperation rebind;


    void Awake()
    {
        walkAction = inputActions.FindAction("PlayerAction/Walk");
        jumpAction = inputActions.FindAction("PlayerAction/Jump");
        shootAction = inputActions.FindAction("PlayerAction/Shoot");

        SceneChanger sceneChanger = Object.FindFirstObjectByType<SceneChanger>().GetComponent<SceneChanger>();
        if (sceneChanger.isReplay)
        {
            isPlayback = true;
            inputRecording = sceneChanger.inputRecording;
        }
        else
        {
            isPlayback = false;
        }
    }

    void OnEnable()
    {
        inputActions.FindAction("PlayerAction/Walk").Enable();
        inputActions.FindAction("PlayerAction/Jump").Enable();
        inputActions.FindAction("PlayerAction/Shoot").Enable();
    }

    void OnDisable()
    {
        walkAction.Disable();
        jumpAction.Disable();
        shootAction.Disable();
    }

    private void FixedUpdate()
    {
        if (isPlayback)
        {
            if (frameCount < inputRecording.Count)
            {
                inputData = inputRecording[frameCount];
                ProcessData(inputData);
            }
            else
            {
                Object.FindFirstObjectByType<SceneChanger>().GetComponent<SceneChanger>().LoadReplayScene();
            }
        }
        else
        {
            inputData = new InputRoot
            {
                walkInput = fixedWalkInput,
                jumpPressed = bufferedJump,
                shootPressed = bufferedShot
            };
            bufferedJump = false;
            bufferedShot = false;
            inputRecording.Add(inputData);
            ProcessData(inputData);
        }
        frameCount++;
    }

    private void Update()
    {
        if (isPlayback)
        {
            if (jumpAction.WasPressedThisFrame())
            {
                Object.FindFirstObjectByType<SceneChanger>().GetComponent<SceneChanger>().LoadReplayScene();
            }
        }
        else
        {
            fixedWalkInput = walkAction.ReadValue<float>();
            bufferedJump |= jumpAction.WasPressedThisFrame();
            bufferedShot |= shootAction.WasPressedThisFrame();
        }
    }

    private void ProcessData(InputRoot data)
    {
        //Debug.Log("it's doing something");
        if (data.walkInput > 0.1f)
        {
            rightCommand.Execute(player);
        }
        else if (data.walkInput < -0.1f)
        {
            leftCommand.Execute(player);
        }
        else if (data.walkInput == 0)
        {
            nonCommand.Execute(player);
        }
        if (data.jumpPressed)
        {
            jumpCommand.Execute(player);
        }
        if (data.shootPressed)
        {
            shootCommand.Execute(player);
        }
    }
}