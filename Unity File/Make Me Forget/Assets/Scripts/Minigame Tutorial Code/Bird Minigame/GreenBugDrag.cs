using UnityEngine;
using UnityEngine.EventSystems;
using FMODUnity;

public class GreenBugDrag : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;

    // Store the bug's starting position.
    private Vector2 startPosition;

    public GameObject bird;
    public GameObject heldItemCanvas;
    public GameObject dialogueImage;
    public GameObject birdsHungry;
    public GameObject birdsFlight;

    [SerializeField] public static bool birdsFed = false;

    [Header("Bird Flight")]
    public BirdFlight[] birdsToFly;

    [Header("Audio Settings")]
    [SerializeField] private EventReference _dragBugSound;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        // Remember where the bug starts.
        startPosition = rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Started dragging the bug!");

        // Play the dragging SFX once when dragging begins.
        if (!_dragBugSound.IsNull)
        {
            RuntimeManager.PlayOneShot(_dragBugSound);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Check if the bug was dropped on the bird.
        if (IsOverBird())
        {
            Debug.Log("Bug fed to the birds!");

            dialogueImage.gameObject.SetActive(false);
            birdsHungry.gameObject.SetActive(false);
            birdsFlight.gameObject.SetActive(true);

            // Make each bird fly away.
            foreach (BirdFlight bird in birdsToFly)
            {
                if (bird != null)
                {
                    bird.FlyAway();
                }
            }

            birdsFed = true;

            // Hide the bug after feeding.
            heldItemCanvas.gameObject.SetActive(false);
        }
        else
        {
            // Return the bug to its starting position.
            rectTransform.anchoredPosition = startPosition;
            Debug.Log("Bug returned to starting position.");
        }
    }

    // Restore the bird-feeding puzzle after loading a save.
    public void RestoreBirdFeeding(bool wasFed)
    {
        birdsFed = wasFed;

        if (!wasFed)
            return;

        if (dialogueImage != null)
            dialogueImage.SetActive(false);

        if (birdsHungry != null)
            birdsHungry.SetActive(false);

        if (birdsFlight != null)
            birdsFlight.SetActive(true);

        if (heldItemCanvas != null)
            heldItemCanvas.SetActive(false);
    }

    private bool IsOverBird()
    {
        // Only allow feeding if the bird is active.
        if (bird == null || !bird.activeInHierarchy)
            return false;

        RectTransform birdRect = bird.GetComponent<RectTransform>();

        if (birdRect != null)
        {
            // Check whether the bug overlaps the bird's UI rectangle.
            return RectTransformUtility.RectangleContainsScreenPoint(
                birdRect,
                RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, rectTransform.position),
                canvas.renderMode == RenderMode.ScreenSpaceOverlay
                    ? null
                    : canvas.worldCamera
            );
        }

        // For a non-UI bird GameObject, check its Collider.
        Collider2D birdCollider = bird.GetComponent<Collider2D>();

        if (birdCollider != null)
        {
            Vector2 bugPosition = rectTransform.position;
            return birdCollider.OverlapPoint(bugPosition);
        }
        return false;
    }
}
