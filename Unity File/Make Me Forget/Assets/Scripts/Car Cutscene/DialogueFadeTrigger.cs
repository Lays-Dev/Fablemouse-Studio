using UnityEngine;
using Yarn.Unity;

public class DialogueFadeTrigger : MonoBehaviour
{
    [Header("References")]
    public DialogueRunner dialogueRunner;
    public SceneFade sceneFade;

    private void Start()
    {
        // Register the command directly with Yarn Spinner
        dialogueRunner.AddCommandHandler("fade_in", FadeIn);
    }

    private void FadeIn()
    {
        sceneFade.StartFadeIn();

        Debug.Log("Dialogue fade started!");
    }
}
