using UnityEngine;
using System.Collections.Generic;
// System.Collections.Generic used for HashSet

// This script makes the truck animation pause when the player is in the trigger zone.
public class TruckProximityStop : MonoBehaviour
{
    [Header("Truck Animation")]
    [Tooltip("Truck Regular GameObject")]
    public Animator truckAnimator;

    [Header("Movement Settings")]
    public float slowDownSpeed = 1f;
    public float speedUpSpeed = 0.5f;

    [Header("Waiting Settings")]
    public float waitBeforeResume = 4f;

    // These variables control the animation speed. Normal animation speed is 1.
    private float currentSpeed = 1f;
    private float targetSpeed = 1f;
    // Negetive because the timer is not currently running.
    private float waitTimer = -1f;

    // HashSet is a list that doesn't allow duplicate entries. 
    // This is used to track the players inside the trigger.
    private HashSet<Collider> playersInside = new HashSet<Collider>();

    private void Update()
    {
        // Waiting before the truck moves again
        // Checking the wait timer
        if (waitTimer >= 0f)
        {
            // Decreasing the timer. Time.deltaTime used to make the timer work regardless of frame rates.
            waitTimer -= Time.deltaTime;

            // Checks if the truck can move now.
            // Did the wait timer finish, and is the player gone
            if (waitTimer <= 0f && playersInside.Count == 0)
            {
                targetSpeed = 1f;
                waitTimer = -1f;

                Debug.Log("Waiting finished! Truck accelerating.");
            }
        }

        // Change animation speed
        // Mathf.MoveTowards(current, target, maxChange);
        currentSpeed = Mathf.MoveTowards( currentSpeed, targetSpeed, (targetSpeed == 0f ? slowDownSpeed : speedUpSpeed) * Time.deltaTime);

        // Checks if the animatior is assigned in the inspector
        if (truckAnimator != null)
        {
            truckAnimator.speed = currentSpeed;
        }
    }

    // Called when something enters the trigger
    private void OnTriggerEnter(Collider other)
    {
        Transform current = other.transform;

        while (current != null)
        {
            // Checks if it has the Player Tag
            if (current.CompareTag("Player"))
            {
                playersInside.Add(other);

                // Cancel waiting if player returns to trigger
                waitTimer = -1f;
                targetSpeed = 0f;

                Debug.Log("Player nearby! Truck braking.");

                return;
            }

            current = current.parent;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (playersInside.Remove(other))
        {
            if (playersInside.Count == 0)
            {
                // Start waiting period
                waitTimer = waitBeforeResume;

                Debug.Log("Player left! Truck waiting.");
            }
        }
    }
}
