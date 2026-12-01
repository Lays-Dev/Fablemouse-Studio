using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

[RequireComponent(typeof(Button))]
public class ButtonSFX : MonoBehaviour
{
    [SerializeField] private EventReference _clickSound;

    private Button _button;

    private void Awake()
    {
        // Get the button attached to this GameObject.
        _button = GetComponent<Button>();

        // Connect the sound to the button click.
        _button.onClick.AddListener(PlaySound);
    }

    private void PlaySound()
    {
        // Play the assigned FMOD event.
        if (!_clickSound.IsNull)
        {
            RuntimeManager.PlayOneShot(_clickSound);
        }
    }

    private void OnDestroy()
    {
        // Remove the listener when the button is destroyed.
        _button.onClick.RemoveListener(PlaySound);
    }
}
