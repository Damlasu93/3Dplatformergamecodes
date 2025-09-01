using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Teleport destinationTeleport;
    [Tooltip ("the effect of teleport")]
    public GameObject teleportEffect;


    private bool teleporterAvailable = true;

    // OnTriggerEnter est appelé quand le Collider other entre dans le déclencheur
    private void OnTriggerEnter(Collider other)
    {
        // reposition the player
        if (other.CompareTag("Player") && teleporterAvailable && destinationTeleport != null && destinationTeleport.teleporterAvailable)
        {
            if (teleportEffect != null)
            {
                Instantiate(teleportEffect, other.transform.position, Quaternion.identity);
                Instantiate(teleportEffect, destinationTeleport.transform.position, Quaternion.identity);
            }
            CharacterController controller = other.GetComponent<CharacterController>();
            if (controller != null && destinationTeleport != null)
            {
                destinationTeleport.teleporterAvailable = false;

                // Désactiver le CharacterController avant de changer la position
                controller.enabled = false;
                other.transform.position = destinationTeleport.transform.position;
                // Réactiver le CharacterController après avoir changé la position
                controller.enabled = true;
            }
        }
    }

    // OnTriggerExit est appelé quand le Collider other cesse de toucher le déclencheur
    private void OnTriggerExit(Collider other)
    {
        // when player exits the teleporter, we make it available again
        if (other.CompareTag("Player"))
        {
            teleporterAvailable = true;
        }
    }
}
