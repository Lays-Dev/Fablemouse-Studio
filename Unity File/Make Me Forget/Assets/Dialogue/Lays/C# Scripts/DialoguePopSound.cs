using UnityEngine;
using System.Threading;
using TMPro;
using Yarn.Markup;
using Yarn.Unity;
using FMODUnity;

// Threading gives acess to CancellationToken.
// TMPro gives acess to text components.
// Markup is used to add instructions and formatting to dialouge.

// Inheriting from Yarn Spinners ActionMarkupHandler.
// To get acesss to dialogue presentation callbacks.
public class DialoguePopSound : ActionMarkupHandler
{
    // EventReference is a variable type used by FMOD, popSound is the variable name.
    [Header("FMOD Sound Effect")]
    public EventReference popSound;

    // Called when the dialogue bubble is ready to display.
    // override is used to replace the Yarn Spinner function with this methods function.
    // Yarnspinners callback OnLineDisplayBegin.
    // MarkupParseResult line is information about the Yarn Spinner line of dialogue.
    // This script will use its own method when MarkupParseResult is called by Yarn Spinner.
    public override void OnLineDisplayBegin( MarkupParseResult line, TMP_Text text )
    {
        RuntimeManager.PlayOneShot(popSound);
    }

    // Required by Yarn Spinner.
    // On PrepareForLine is a callback Yarn Spinner uses when preparing a dialogue line for presentation.
    // This gives the script acess to the dialogue line before it is displayed.
    public override void OnPrepareForLine( MarkupParseResult line, TMP_Text text )
    {
    }

    public override YarnTask OnCharacterWillAppear( int currentCharacterIndex, MarkupParseResult line, CancellationToken cancellationToken)
    {
        return YarnTask.CompletedTask;
    }

    public override void OnLineDisplayComplete()
    {
    }

    public override void OnLineWillDismiss()
    {
    }
}
