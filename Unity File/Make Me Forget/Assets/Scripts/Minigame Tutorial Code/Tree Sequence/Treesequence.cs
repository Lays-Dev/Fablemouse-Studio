using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using FMODUnity;

public class TreeSequence : MonoBehaviour
{
    [Header("Branch")]
    public BranchPickup branchPickup;

    [Header("Player")]
    public Transform player;
    public float hitDistance = 2f;
    public int hitsNeeded = 3;

    [Header("Jason")]
    public GameObject jason;
    public Transform jasonLandPoint;
    public float jasonFallSpeed = 8f;

    [Header("Bird")]
    public GameObject bird;
    public Transform birdFlyToPoint;
    public float birdFlySpeed = 6f;

    [Header("Feeding Mini Game")]
    public MiniGamePart feedingMiniGame;

    [Header("Blocked Area")]
    public GameObject areaBlocker;

    [Header("Events")]
    public UnityEvent onTreeHit;
    public UnityEvent onJasonStartFall;
    public UnityEvent onJasonLanded;

    [Header("Tree Wiggle")]
    public bool wiggleTree = true;
    public float wiggleAmount = 0.1f;

    [Header("Audio Settings")]
    [SerializeField] private EventReference _branchHitSound;
    [SerializeField] private EventReference _treeShakingSound;
    [SerializeField] private EventReference _groundImpactSound;

    private int hits = 0;
    private bool birdsShown = false;
    private bool jasonFalling = false;
    private bool wasHoldingLastFrame = false;
    private float wiggleTimer = 0f;
    private Vector3 treeStartPosition;

    // Allow the save system to read the tree puzzle's progress.
    public int HitCount => hits;
    public bool BirdsShown => birdsShown;
    public bool IsJasonFalling => jasonFalling;

    public void RestoreTreeState(
        int savedHits,
        bool savedBirdsShown,
        bool savedJasonFalling)
    {
        hits = Mathf.Clamp(savedHits, 0, hitsNeeded);
        birdsShown = savedBirdsShown;
        jasonFalling = savedJasonFalling;

        wiggleTimer = 0f;
        transform.position = treeStartPosition;

        wasHoldingLastFrame =
            branchPickup != null && branchPickup.IsHoldingBranch();

        // Feeding the birds permanently disables this interaction.
        if (birdsShown && feedingMiniGame != null)
        {
            feedingMiniGame.enabled = false;

            foreach (Collider c in feedingMiniGame.GetComponents<Collider>())
                c.enabled = false;

            foreach (Collider2D c in feedingMiniGame.GetComponents<Collider2D>())
                c.enabled = false;

            if (feedingMiniGame.interactPrompt != null)
                feedingMiniGame.interactPrompt.SetActive(false);
        }
    }

    private void Start()
    {
        treeStartPosition = transform.position;

        // jason n the bird r hiding until the birbs get fed hehe
        if (jason != null) jason.SetActive(false);
        if (bird != null) bird.SetActive(false);
    }

    private void Update()
    {
        // birbs got fed!! show jason n the bird
        if (GreenBugDrag.birdsFed == true && !birdsShown)
        {
            if (jason != null) jason.SetActive(true);
            if (bird != null) bird.SetActive(true);
            birdsShown = true;

            // Feeding minigame is done.
            if (feedingMiniGame != null)
            {
                feedingMiniGame.enabled = false;

                foreach (var c in feedingMiniGame.GetComponents<Collider>())
                    c.enabled = false;

                foreach (var c in feedingMiniGame.GetComponents<Collider2D>())
                    c.enabled = false;

                if (feedingMiniGame.interactPrompt != null)
                    feedingMiniGame.interactPrompt.SetActive(false);
            }
        }

        // bird said bye and dipped
        if (bird != null && bird.activeSelf && birdFlyToPoint != null)
        {
            bird.transform.position = Vector3.MoveTowards(
                bird.transform.position,
                birdFlyToPoint.position,
                birdFlySpeed * Time.deltaTime
            );

            if (bird.transform.position == birdFlyToPoint.position)
            {
                bird.SetActive(false);
            }
        }

        // dude falls down lmao
        if (jasonFalling)
        {
            jason.transform.position = Vector3.MoveTowards(
                jason.transform.position,
                jasonLandPoint.position,
                jasonFallSpeed * Time.deltaTime
            );

            // Jason hits the ground.
            if (jason.transform.position == jasonLandPoint.position)
            {
                // Play ground impact SFX.
                if (!_groundImpactSound.IsNull)
                {
                    RuntimeManager.PlayOneShot(
                        _groundImpactSound,
                        jason.transform.position
                    );
                }

                if (areaBlocker != null)
                    areaBlocker.SetActive(false);

                jasonFalling = false;
                onJasonLanded.Invoke();
            }
        }

        // tree goes wiggle wiggle
        if (wiggleTimer > 0f)
        {
            wiggleTimer -= Time.deltaTime;

            float offset =
                Mathf.Sin(wiggleTimer * 80f) * wiggleAmount;

            transform.position =
                treeStartPosition + new Vector3(offset, 0f, 0f);

            if (wiggleTimer <= 0f)
                transform.position = treeStartPosition;
        }

        // lona needs le branch first
        bool holding =
            branchPickup != null && branchPickup.IsHoldingBranch();

        bool canHit =
            holding && wasHoldingLastFrame && hits < hitsNeeded;

        wasHoldingLastFrame = holding;

        if (!canHit || player == null)
            return;

        // is lona close enough to the tree
        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        // press E to bonk
        if (distance <= hitDistance &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            HitTree();
        }
    }

    // bonk
    private void HitTree()
    {
        // Play swing and hit SFX.
        if (!_branchHitSound.IsNull)
        {
            RuntimeManager.PlayOneShot(
                _branchHitSound, transform.position
            );
        }

        hits++;
        Debug.Log("bonk! " + hits + "/" + hitsNeeded);
        onTreeHit.Invoke();

        if (wiggleTree)
        {
            wiggleTimer = 0.25f;

            // Play tree shaking SFX.
            if (!_treeShakingSound.IsNull)
            {
                RuntimeManager.PlayOneShot(
                    _treeShakingSound, transform.position
                );
            }
        }

        // third bonk, jason's going down
        if (hits >= hitsNeeded)
        {
            jasonFalling = true;
            Debug.Log("jason fell lmao");
            onJasonStartFall.Invoke();
        }
    }
}