using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;
using FMOD.Studio;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _moveSpeed = 3.5f;
    [SerializeField] private float _sprintSpeed = 8f;

    [Header("Jump Settings")]
    [SerializeField] private float _jumpHeight = 5f;

    [Tooltip("Seconds between jumps.")]
    [SerializeField] private float _jumpCooldown = 1f;

    [Header("Slope Settings")]
    [SerializeField] private float _maxSlopeAngle = 45f;

    [Header("Audio Settings")]
    [SerializeField] private EventReference _jumpSound;
    [SerializeField] private EventReference _walkSound;
    [SerializeField] private EventReference _landingSound;
    [SerializeField] private float _footstepInterval = 0.54f;
    [Tooltip("Seconds between footsteps while sprinting.")]
    [SerializeField] private float _sprintFootstepInterval = 0.3f;

    private float _footstepTimer;

    private Rigidbody _rigidbody;
    private PlayerInput _playerInput;

    private InputAction _moveAction;
    private InputAction _sprintAction;
    private InputAction _jumpAction;

    private bool _jumpRequested;
    private float _nextJumpTime;

    private bool _playerFrozen;
    public bool IsFrozen => _playerFrozen;

    // How many things currently want the player frozen (dialogue, minigame, etc.).
    // She only unfreezes when this gets back to 0.
    private int _freezeCount;

    private RigidbodyConstraints _originalConstraints;

    private readonly ContactPoint[] _contacts = new ContactPoint[32];

    private bool _isGrounded;
    private bool _hasBeenGrounded;
    private bool _hasBeenAirborne;
    private bool _touchingSteepSurface;
    private Vector3 _steepSurfaceNormal;
    private string _groundTypeTag;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _playerInput = GetComponent<PlayerInput>();

        if (_rigidbody == null)
        {
            Debug.LogError("Player needs a Rigidbody.");
            enabled = false;
            return;
        }

        if (_playerInput == null)
        {
            Debug.LogError("Player needs a PlayerInput component.");
            enabled = false;
            return;
        }

        _moveAction = _playerInput.actions["Move"];
        _sprintAction = _playerInput.actions["Sprint"];
        _jumpAction = _playerInput.actions["Jump"];
    }

    public void FreezePlayer()
    {
        _freezeCount++;

        // Already frozen by something else, just count this one.
        if (_freezeCount > 1)
            return;

        _playerFrozen = true;
        _jumpRequested = false;
        _footstepTimer = 0f;

        // Stop all movement (kinematic bodies can't have velocity set).
        if (!_rigidbody.isKinematic)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        // Freeze movement during dialogue/minigames.
        _originalConstraints = _rigidbody.constraints;
        _rigidbody.constraints =
            _originalConstraints | RigidbodyConstraints.FreezePosition;

        Debug.Log("PLAYER FROZEN!");
    }

    public void UnfreezePlayer()
    {
        if (_freezeCount == 0)
            return;

        _freezeCount--;

        // Something else still wants her frozen.
        if (_freezeCount > 0)
            return;

        _rigidbody.constraints = _originalConstraints;

        if (!_rigidbody.isKinematic)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        _playerFrozen = false;

        Debug.Log("PLAYER UNFROZEN!");
    }

    private void Update()
    {
        if (_playerFrozen)
            return;

        // Only jump when grounded and off cooldown.
        if (_jumpAction != null &&
            _jumpAction.WasPressedThisFrame() &&
            Time.time >= _nextJumpTime &&
            _isGrounded)
        {
            _jumpRequested = true;
            _nextJumpTime = Time.time + _jumpCooldown;
        }
    }

    private void FixedUpdate()
    {
        if (_playerFrozen)
        {
            _footstepTimer = 0f;
            return;
        }

        if (_hasBeenGrounded && !_isGrounded)
        {
            _hasBeenAirborne = true;
        }

        if (_moveAction == null || _sprintAction == null)
            return;

        Vector2 moveInput = _moveAction.ReadValue<Vector2>();

        bool isSprinting = _sprintAction.IsPressed();
        float currentSpeed = _moveSpeed;

        if (isSprinting)
        {
            currentSpeed = _sprintSpeed;
        }

        Vector3 movement = new Vector3(
            moveInput.x * currentSpeed,
            0f,
            moveInput.y * currentSpeed
        );

        Vector3 velocity = _rigidbody.linearVelocity;

        // Restrict movement against steep surfaces.
        if (_touchingSteepSurface)
        {
            float movementIntoSurface =
                Vector3.Dot(movement, -_steepSurfaceNormal);

            if (movementIntoSurface > 0f)
            {
                movement = Vector3.ProjectOnPlane(
                    movement,
                    _steepSurfaceNormal
                );

                movement.y = 0f;

                if (_isGrounded &&
                    !_jumpRequested &&
                    velocity.y > 0f)
                {
                    velocity.y = 0f;
                }
            }
        }

        velocity.x = movement.x;
        velocity.z = movement.z;

        if (_jumpRequested)
        {
            velocity.y = Mathf.Sqrt(
                2f * Mathf.Abs(Physics.gravity.y) * _jumpHeight
            );

            // Play jumping SFX.
            if (!_jumpSound.IsNull)
            {
                SetGroundTypeParameter();
                RuntimeManager.PlayOneShot(
                    _jumpSound, transform.position
                );
            }

            _jumpRequested = false;
            _footstepTimer = 0f;
        }
        else
        {
            // Measure actual horizontal movement.
            Vector3 horizontalVelocity = _rigidbody.linearVelocity;
            horizontalVelocity.y = 0f;

            // Play footsteps while grounded and moving.
            if (_isGrounded &&
                moveInput.magnitude > 0.1f &&
                horizontalVelocity.magnitude > 0.1f)
            {
                _footstepTimer += Time.fixedDeltaTime;
                float footstepInterval = isSprinting
                    ? _sprintFootstepInterval
                    : _footstepInterval;

                if (_footstepTimer >= footstepInterval)
                {
                    if (!_walkSound.IsNull)
                    {
                        PlayFootstep();
                    }

                    _footstepTimer = 0f;
                }
            }
            else
            {
                _footstepTimer = 0f;
            }
        }

        _rigidbody.linearVelocity = velocity;

        // Clear contact information after using it.
        CheckSurfaces();
    }

    private void OnCollisionStay(Collision collision)
    {
        int contactCount = collision.GetContacts(_contacts);

        for (int i = 0; i < contactCount; i++)
        {
            ContactPoint contact = _contacts[i];

            float surfaceAngle = Vector3.Angle(
                contact.normal,
                Vector3.up
            );

            if (surfaceAngle <= _maxSlopeAngle)
            {
                _isGrounded = true;
                _groundTypeTag = IsGroundTypeTag(collision.collider.tag)
                    ? collision.collider.tag
                    : null;

                if (_hasBeenAirborne)
                {
                    if (!_landingSound.IsNull)
                    {
                        SetGroundTypeParameter();
                        RuntimeManager.PlayOneShot(
                            _landingSound, transform.position
                        );
                    }

                    _hasBeenAirborne = false;
                }

                _hasBeenGrounded = true;
            }
            else
            {
                if (!_touchingSteepSurface ||
                    surfaceAngle >
                    Vector3.Angle(_steepSurfaceNormal, Vector3.up))
                {
                    _touchingSteepSurface = true;
                    _steepSurfaceNormal = contact.normal;
                }
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        OnCollisionStay(collision);
    }

    private void PlayFootstep()
    {
        SetGroundTypeParameter();

        EventInstance instance = RuntimeManager.CreateInstance(_walkSound);
        instance.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));
        instance.start();
        instance.release();
    }

    private void SetGroundTypeParameter()
    {
        if (!string.IsNullOrEmpty(_groundTypeTag))
        {
            FMOD.RESULT result =
                RuntimeManager.StudioSystem.setParameterByNameWithLabel(
                    "groundType", _groundTypeTag
                );

            if (result != FMOD.RESULT.OK)
            {
                Debug.LogWarning(
                    $"Failed to set FMOD groundType to '{_groundTypeTag}': {result}",
                    this
                );
            }
        }
    }

    private static bool IsGroundTypeTag(string tag)
    {
        return tag == "Grass" ||
               tag == "Carpet" ||
               tag == "Tile" ||
               tag == "Stone";
    }

    private void CheckSurfaces()
    {
        _isGrounded = false;
        _touchingSteepSurface = false;
        _steepSurfaceNormal = Vector3.zero;
    }
}