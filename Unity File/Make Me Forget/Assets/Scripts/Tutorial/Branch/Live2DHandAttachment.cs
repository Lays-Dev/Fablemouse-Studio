using UnityEngine;
using Live2D.Cubism.Core;
using System.Reflection;
// Cubism.Core is used for CubismDrawable and CubismParameter.
// System Reflection is used to acess fields inside other components even if they are not public.

// Script Purpose: To make the held branch follow Little Lona's hand movement and switch between rendering in front or in back of her.

public class Live2DHandAttachment : MonoBehaviour
{
    // Variable that stores a reference to a Live2D Drawable.
    [Header("Live2D Hand")]
    public CubismDrawable handDrawable;

    [Header("Animation Parameter")]
    public CubismParameter armParameter;

    [Header("Held Object")]
    public Transform objectToFollow;

    [Header("Position Adjustment")]
    public Vector3 positionOffset;

    [Header("Rendering")]
    public Component interceptController;
    public CubismDrawable frontTarget;
    public CubismDrawable behindTarget;

    [Header("Animation Threshold")]
    public float switchValue = 0f;

    private bool currentlyInFront;
    private FieldInfo targetField;

    void Start()
    {
        if (interceptController != null)
        {
            targetField = interceptController.GetType().GetField(
                "_targetArtMesh",
                BindingFlags.Instance | BindingFlags.NonPublic
            );
        }

        currentlyInFront = armParameter != null &&
                           armParameter.Value >= switchValue;

        UpdateDrawingOrder(true);
    }

    void LateUpdate()
    {
        FollowHand();
        UpdateDrawingOrder(false);
    }

    void FollowHand()
    {
        if (handDrawable == null || objectToFollow == null)
            return;

        Vector3[] vertices = handDrawable.VertexPositions;

        if (vertices == null || vertices.Length == 0)
            return;

        Vector3 center = Vector3.zero;

        foreach (Vector3 vertex in vertices)
            center += vertex;

        center /= vertices.Length;

        Vector3 worldPosition =
            handDrawable.transform.TransformPoint(center);

        Vector3 offset =
            handDrawable.transform.TransformVector(positionOffset);

        objectToFollow.position = worldPosition + offset;
    }

    void UpdateDrawingOrder(bool forceUpdate)
    {
        if (armParameter == null ||
            interceptController == null ||
            targetField == null)
            return;

        bool shouldBeInFront =
            armParameter.Value >= switchValue;

        if (!forceUpdate && shouldBeInFront == currentlyInFront)
            return;

        currentlyInFront = shouldBeInFront;

        CubismDrawable target = currentlyInFront
            ? frontTarget
            : behindTarget;

        if (target != null)
        {
            targetField.SetValue(interceptController, target);
        }
    }
}
