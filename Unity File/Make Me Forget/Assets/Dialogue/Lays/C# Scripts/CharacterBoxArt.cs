using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterBoxArt : MonoBehaviour
{
    [Header("Dialogue UI")]
    public TMP_Text characterNameText;
    public Image boxBackground;

    [Header("Character Dialogue Boxes")]
    public Sprite lonaBox;
    public Sprite jasonBox;
    public Sprite narratorBox;
    public Sprite driverBox;

    private string currentCharacter = "";

    void Update()
    {
        if(characterNameText.text != currentCharacter)
        {
            currentCharacter = characterNameText.text;
            ChangeDialogueBox();
        }

        //if (characterNameText.text == "Jason")
        //    boxBackground.sprite = jasonBox;
        //else
        //    boxBackground.sprite = lonaBox;
    }

        
    void ChangeDialogueBox()
    {
        if (currentCharacter == "Jason")
        {
            boxBackground.sprite = jasonBox;
        }
        // Lona also goes by Little Lona at some points
        else if (currentCharacter == "Lona")
        {
            boxBackground.sprite = lonaBox;
        }
        else if (currentCharacter == "Narrator")
        {
            boxBackground.sprite = narratorBox;
        }
        else if (currentCharacter == "Driver")
        {
            boxBackground.sprite = driverBox;
        }
        else
        {
            // Default dialogue box
            boxBackground.sprite = lonaBox;
        }
    }
}