using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class InteractableDialogue : MonoBehaviour
{
    [SerializeField] private string[] _dialogueNodes;

    private bool _playerInRange;
    private int _currentDialogueIndex = 0;
    private InputAction _interactAction;
    private InputAction _continueAction;
    private DialogueRunner _dialogueRunner;
    private PlayerMovement _player;
    private bool _frozeByMe;   // only unfreeze if WE froze her (proximity dialogue doesnt freeze)

    private void Awake()
    {
        _dialogueRunner = FindFirstObjectByType<DialogueRunner>();
        if (_dialogueRunner == null) Debug.LogError("Scene needs a Dialogue Runner.");
        else _dialogueRunner.onDialogueComplete.AddListener(OnDialogueComplete);

        PlayerInput playerInput = FindFirstObjectByType<PlayerInput>();
        if (playerInput == null) { Debug.LogError("Scene needs a PlayerInput component."); return; }

        _player = playerInput.GetComponent<PlayerMovement>();
        _continueAction = playerInput.actions["ContinueDialogue"];
        _interactAction = playerInput.actions["Interact"];
        if (_continueAction == null) Debug.LogError("PlayerInput needs a ContinueDialogue action.");
    }

    private void Update()
    {
        if (_dialogueRunner == null || Time.timeScale == 0f) return;   // nothing while paused

        // E to talk
        if (_playerInRange && _interactAction != null && _interactAction.WasPressedThisFrame() && !_dialogueRunner.IsDialogueRunning)
            StartCurrentDialogue();

        // space = next line. every NPC runs this so if lines skip, this is why
        if (_continueAction != null && _continueAction.WasPressedThisFrame() && _dialogueRunner.IsDialogueRunning)
            _dialogueRunner.RequestNextLine();
    }

    private void StartCurrentDialogue()
    {
        if (_dialogueNodes == null || _dialogueNodes.Length == 0) { Debug.LogWarning($"{gameObject.name} has no dialogue nodes assigned."); return; }

        if (_player != null && !_frozeByMe) { _player.FreezePlayer(); _frozeByMe = true; }

        _dialogueRunner.StartDialogue(_dialogueNodes[_currentDialogueIndex]);
        if (_currentDialogueIndex < _dialogueNodes.Length - 1) _currentDialogueIndex++;
    }

    private void OnDialogueComplete()
    {
        if (!_frozeByMe) return;
        _frozeByMe = false;
        if (_player != null) _player.UnfreezePlayer();
    }

    private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) _playerInRange = true; }
    private void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) _playerInRange = false; }

    private void OnDestroy()
    {
        if (_dialogueRunner != null) _dialogueRunner.onDialogueComplete.RemoveListener(OnDialogueComplete);
        if (_frozeByMe && _player != null) _player.UnfreezePlayer();   // dont leave her stuck
    }
}