using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rebinding : MonoBehaviour
{
    //I asked AI for help on this one cuz I couldn't find any useful videos and it kept talking about InputActionRebindingExtensions,
    //this took brunt of my will to do, but I read the entire page on InputActionRebindingExtensions and can only pray this works right.
    [SerializeField] InputActionAsset inputActions;

    [SerializeField] private TextMeshProUGUI leftText;
    [SerializeField] private TextMeshProUGUI rightText;
    [SerializeField] private TextMeshProUGUI jumpText;
    [SerializeField] private TextMeshProUGUI shootText;


    InputActionRebindingExtensions.RebindingOperation rebindingOperation;

    private void Start()
    {
        UpdateAllLabels();
    }

    public void LeftRebind()
    {
        Rebind("PlayerAction/Walk", GetWalkIndex("PlayerAction/Walk", "negative"), leftText);
    }

    public void RightRebind()
    {
        Rebind("PlayerAction/Walk", GetWalkIndex("PlayerAction/Walk", "positive"), rightText);
    }

    public void JumpRebind()
    {
        Rebind("PlayerAction/Jump", GetJumpIndex("PlayerAction/Jump"), jumpText);
    }
    public void ShootRebind()
    {
        Rebind("PlayerAction/Shoot", GetShootIndex("PlayerAction/Shoot"), shootText);
    }

    void Rebind(string actionName, int bindIndex, TextMeshProUGUI targetText)
    {
        if (rebindingOperation != null || bindIndex < 0)
        {
            return;
        }

        if (targetText != null)
        {
            targetText.text = "Press a key...";
        }

        InputAction action = inputActions.FindAction(actionName);
        InputAction tempAction = action;
        action.Disable();

        rebindingOperation = action.PerformInteractiveRebinding(bindIndex)
            .WithCancelingThrough("<Keyboard>/backspace")
            .WithControlsExcluding(tempAction.GetBindingDisplayString())
            .WithControlsExcluding("PlayerAction/Jump")
            .WithControlsExcluding("PlayerAction/Shoot")
            .OnComplete(operation =>
            {
                FinishRebind(action, operation);
            })
            .OnCancel(operation =>
            {
                FinishRebind(action, operation);
            });
        rebindingOperation.Start();
    }

    private void FinishRebind(InputAction action, InputActionRebindingExtensions.RebindingOperation operation)
    {
        action.Enable();
        operation.Dispose();
        rebindingOperation = null;

        // Refresh the UI text to show the newly bound key (or old key if cancelled)
        UpdateAllLabels();
    }

    private void UpdateAllLabels()
    {
        UpdateLabel("PlayerAction/Walk", GetWalkIndex("PlayerAction/Walk", "negative"), leftText);
        UpdateLabel("PlayerAction/Walk", GetWalkIndex("PlayerAction/Walk", "positive"), rightText);
        UpdateLabel("PlayerAction/Jump", GetJumpIndex("PlayerAction/Jump"), jumpText);
        UpdateLabel("PlayerAction/Shoot", GetJumpIndex("PlayerAction/Shoot"), shootText);
    }

    private void UpdateLabel(string actionName, int bindIndex, TextMeshProUGUI targetText)
    {
        if (targetText == null || bindIndex < 0) return;

        InputAction action = inputActions.FindAction(actionName);
        // GetBindingDisplayString turns "<Keyboard>/a" into a clean "A"
        targetText.text = action.GetBindingDisplayString(bindIndex);
    }

    //getting the key indexes for the Rebind method 
    int GetJumpIndex(string actionName)
    {
        InputAction action = inputActions.FindAction(actionName);

        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (!action.bindings[i].isComposite)
            {
                return i;
            }
        }
        return -1;
    }
    int GetWalkIndex(string actionName, string direction)
    {
        InputAction action = inputActions.FindAction(actionName);

        for (int i = 0; i < action.bindings.Count; i++)
        {
            InputBinding binding = action.bindings[i];

            if (binding.isPartOfComposite && binding.name == direction)
            {
                return i;
            }
        }

        return -1;
    }

    int GetShootIndex(string actionName)
    {
        InputAction action = inputActions.FindAction(actionName);
        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (!action.bindings[i].isComposite)
            {
                return i;
            }
        }
        return -1;
    }
}