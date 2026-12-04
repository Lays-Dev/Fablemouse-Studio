using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Button))]
public class ButtonShake : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private float _shakeDuration = 0.3f;
    [SerializeField] private float _shakeAmount = 8f;
    [SerializeField] private float _shakeSpeed = 60f;

    private RectTransform _rectTransform;
    private Vector2 _originalPosition;
    private Coroutine _shakeCoroutine;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    // Shake whenever the mouse enters the button.
    public void OnPointerEnter(PointerEventData eventData)
    {
        Shake();
    }

    public void Shake()
    {
        // Prevent multiple shakes from overlapping.
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
            _rectTransform.anchoredPosition = _originalPosition;
        }

        _originalPosition = _rectTransform.anchoredPosition;

        _shakeCoroutine = StartCoroutine(ShakeAnimation());
    }

    private IEnumerator ShakeAnimation()
    {
        float elapsedTime = 0f;

        while (elapsedTime < _shakeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            // Gradually reduce the strength of the shake.
            float strength = 1f - Mathf.Clamp01(
                elapsedTime / _shakeDuration
            );

            // Move the button left and right.
            float offset = Mathf.Sin(elapsedTime * _shakeSpeed)
                * _shakeAmount * strength;

            _rectTransform.anchoredPosition =
                _originalPosition + new Vector2(offset, 0f);

            yield return null;
        }

        // Return the button to its original position.
        _rectTransform.anchoredPosition = _originalPosition;
        _shakeCoroutine = null;
    }

    private void OnDisable()
    {
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
            _rectTransform.anchoredPosition = _originalPosition;
            _shakeCoroutine = null;
        }
    }
}
