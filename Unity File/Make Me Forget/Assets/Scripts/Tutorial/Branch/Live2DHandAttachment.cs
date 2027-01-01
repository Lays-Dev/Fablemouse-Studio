using UnityEngine;
using Live2D.Cubism.Core;
using System.Reflection;
// Cubism.Core is used for CubismDrawable and CubismParameter.
// System Reflection is used to acess fields inside other components even if they are not public.

// Script Purpose: To make the held branch follow Little Lona's hand movement and switch between rendering in front or in back of her.

public class Live2DHandAttachment : MonoBehaviour
{
    // Variable that stores a reference to a Live2D Drawable.
    // Assign the Live2D object that contains the animated hand artwork.
    [Header("Live2D Hand")]
    public CubismDrawable handDrawable;

    // Variable that stores the Live2D arm animation parameter. 
    // This is used to read the value of the arm to then match that value of the branch.
    // To make the branch appear behind Little Lona when she swings her arm back.
    [Header("Animation Parameter")]
    public CubismParameter armParameter;

    // The object to move.
    // Transform stores position, rotation, and scale.
    [Header("Held Object")]
    public Transform objectToFollow;

    // Vector3 stores X, Y, Z. Horizontal, Vertical, Depth
    // The branch is moved to the right and up in relation to the hands position.
    [Header("Position Adjustment")]
    public Vector3 positionOffset;

    // The rendering section is responsible for the branch apperaring infront or behind.
    [Header("Rendering")]
    // Stores a reference to the Cubism Rendering Intercept Controller attached to Branch Held gameobject.
    public Component interceptController;
    // Stores the Live2D Drawable that should appear behind the branch.
    public CubismDrawable frontTarget;
    // Stores the Live2D Drawable that should appear infront of the branch.
    public CubismDrawable behindTarget;

    // Determins when the branch switches rendering positions. 
    // Arm is behind when the valuse is below 0. Arm is infront when the value is at or over 0.
    [Header("Animation Threshold")]
    public float switchValue = 0f;


    private bool currentlyInFront;
    // FieldInfo is from the Refleciton Library. 
    private FieldInfo targetField;

    // Called when script is enabled.
    void Start()
    {
        // Finding the rendering controller.
        // It should be assigned in the inspector.
        if (interceptController != null)
        {
            // Finds the type of component assigned, searches for a field in the component, name of the field.
            // Binding Instance tells Reflection to look for a field belonging to an individual component instance.
            // Beinding NonPublic allows Reflection to find private feilds.
            // All of this is done to find the setting that the branch should be inserted relative to.
            targetField = interceptController.GetType().GetField(
                "_targetArtMesh",
                BindingFlags.Instance | BindingFlags.NonPublic
            );
        }
        // Null check and checks the arms current position.
        currentlyInFront = armParameter != null &&
                           armParameter.Value >= switchValue;

        // Calls drawing order method.
        UpdateDrawingOrder(true);
    }

    // Called once per frame after Update().
    void LateUpdate()
    {
        // Method that updates the branches position.
        FollowHand();
        // Checks if the branch needs to switch from the front to the back.
        UpdateDrawingOrder(false);
    }

    // Have the branch follow Little Lona's hand.
    void FollowHand()
    {
        // Stop the method from running if these references are missing in the inspector.
        if (handDrawable == null || objectToFollow == null)
            return;
        // Read the animated mesh.
        Vector3[] vertices = handDrawable.VertexPositions;
        // Check vertices. If none, stop the method.
        if (vertices == null || vertices.Length == 0)
            return;
        // Find the center position.
        Vector3 center = Vector3.zero;
        // Adding the vertices.
        foreach (Vector3 vertex in vertices)
            center += vertex;
        // Calculating the average.
        center /= vertices.Length;
        // Convert to world position.
        Vector3 worldPosition =
            handDrawable.transform.TransformPoint(center);
        // Apply the offset.
        Vector3 offset =
            handDrawable.transform.TransformVector(positionOffset);
        // Move the branch.
        objectToFollow.position = worldPosition + offset;
    }

    // Controls the branches rendering position.
    void UpdateDrawingOrder(bool forceUpdate)
    {
        // Null check.
        if (armParameter == null ||
            interceptController == null ||
            targetField == null)
            return;
        // Determining the rendering position.
        bool shouldBeInFront =
            armParameter.Value >= switchValue;
        // Check for changes.
        if (!forceUpdate && shouldBeInFront == currentlyInFront)
            return;
        // Remember the new position.
        currentlyInFront = shouldBeInFront;
        // Select the correct target. Using ternary operator.
        CubismDrawable target = currentlyInFront
            ? frontTarget
            : behindTarget;
        // Checking the selected target.
        if (target != null)
        {
            // Changing the Live2D rendering target.
            targetField.SetValue(interceptController, target);
        }
    }
}
