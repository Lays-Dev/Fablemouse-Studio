using UnityEngine;
using FMODUnity;

public class BranchManager : MonoBehaviour
{
    public GameObject branchImage;

    [Header("Audio Settings")]
    [SerializeField] private EventReference _itemFallingSound;
    [SerializeField] private EventReference _groundImpactSound;

    private bool branchMoved = false;

    public bool HasBranchMoved => branchMoved;

    public void RestoreBranchMoved(bool wasMoved)
    {
        // Restore whether the branch has already fallen.
        branchMoved = wasMoved;
    }

    private void Update()
    {
        // Check whether the birds have been fed.
        if (GreenBugDrag.birdsFed == true && !branchMoved)
        {
            // Show the branch.
            branchImage.SetActive(true);

            // Play the falling sound.
            if (!_itemFallingSound.IsNull)
            {
                RuntimeManager.PlayOneShot(_itemFallingSound, branchImage.transform.position);
            }

            // Get the branch's current position.
            Vector3 position = branchImage.transform.position;

            // Move the branch down by 10 units.
            position.y -= 10f;

            // Apply the new position.
            branchImage.transform.position = position;

            // Play ground impact SFX.
            if (!_groundImpactSound.IsNull)
            {
                RuntimeManager.PlayOneShot( _groundImpactSound, branchImage.transform.position);
            }

            // Make sure this only happens once.
            branchMoved = true;
        }
    }
}

