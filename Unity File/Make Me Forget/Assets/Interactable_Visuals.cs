using UnityEngine;
using FMODUnity;

public class DistanceVisualTrigger : MonoBehaviour
{
    [Header("Distance Thresholds")]
    [SerializeField] private float closerDistance = 1.5f;

    [Header("Parent Visual GameObjects")]
    [SerializeField] private GameObject outerVisualParent;
    [SerializeField] private GameObject closerVisualParent;

    [Header("Settings")]
    [SerializeField] private string targetTag = "Player";
    [SerializeField] private bool hideFarOnExit = true;
    [SerializeField] private bool hideNearOnExit = true;

    [Header("Audio")]
    [SerializeField] private EventReference closerDistanceEvent;

    private bool wasWithinCloserDistance;

    private void Start()
    {
        if (outerVisualParent != null) outerVisualParent.SetActive(false);
        if (closerVisualParent != null) closerVisualParent.SetActive(false);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag(targetTag)) return;

        float distance = Vector3.Distance(transform.position, other.transform.position);

        if (distance <= closerDistance)
        {
            if (!wasWithinCloserDistance && !closerDistanceEvent.IsNull)
                RuntimeManager.PlayOneShot(closerDistanceEvent, transform.position);

            wasWithinCloserDistance = true;
            if (closerVisualParent != null) closerVisualParent.SetActive(true);
            if (outerVisualParent != null) outerVisualParent.SetActive(false);
        }
        else
        {
            wasWithinCloserDistance = false;
            if (outerVisualParent != null) outerVisualParent.SetActive(true);
            if (closerVisualParent != null) closerVisualParent.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(targetTag)) return;

        wasWithinCloserDistance = false;
        if (hideFarOnExit && outerVisualParent != null)
            outerVisualParent.SetActive(false);
        if (hideNearOnExit && closerVisualParent != null)
            closerVisualParent.SetActive(false);
    }

    // Draws a yellow wireframe circle/sphere in the Scene view so you can visually tune Closer Distance
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, closerDistance);
    }
}
