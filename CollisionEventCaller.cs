using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Class which calls unity events on collisions
/// </summary>
public class CollisionEventCaller : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The event to call on collisions")]
    public UnityEvent collisionEvent = new UnityEvent();
    [Tooltip("The tag needed to activate the collision event")]
    public string requiredTag = ""; // a value of "" makes all tags valid including a lack of a tag

    /// <summary>
    /// 3D collision function, tries to call the collision event
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        TryCallEvent(collision.gameObject);
    }

    /// <summary>
    /// 2D collision function, tries to call the collision event
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryCallEvent(collision.gameObject);
    }

    /// <summary>
    /// 3D trigger function, tries to call the collision event
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        TryCallEvent(other.gameObject);
    }

    /// <summary>
    /// 2D trigger function, tries to call the collision event
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryCallEvent(collision.gameObject);
    }

    /// <summary>
    /// Always returns true (all layers are valid now)
    /// </summary>
    private bool TestLayer(int layer)
    {
        return true;
    }

    /// <summary>
    /// Tests if a tag is valid for the purposes of the collision event
    /// </summary>
    private bool TestTag(string tag)
    {
        if (requiredTag != "")
        {
            return tag == requiredTag;
        }
        return true;
    }

    /// <summary>
    /// Tests if the parameter game object is valid, and if it is, calls the collision event
    /// </summary>
    private void TryCallEvent(GameObject caller)
    {
        Debug.Log($"Collision détectée avec {caller.name}, tag={caller.tag}, layer={caller.layer}");

        if (TestLayer(caller.layer) && TestTag(caller.tag))
        {
            Debug.Log("→ Conditions valides, event lancé !");
            collisionEvent.Invoke();
        }
        else
        {
            Debug.Log("→ Conditions NON valides, event ignoré");
        }
    }
}
