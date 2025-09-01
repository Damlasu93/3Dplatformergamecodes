using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorUnlocker : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
                    Cursor.lockState = CursorLockMode.None; // Free the cursor
            Cursor.visible = true;                  // Show the cursor
        

    }

    // Update is called once per frame
    
}
