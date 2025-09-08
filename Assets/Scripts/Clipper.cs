using UnityEngine;
using UnityEngine.InputSystem;

public class Clipper : MonoBehaviour
{
    // ...existing code...

    public GameObject box2;    // Assign Box 2 in inspector
    public GameObject joint3;  // Assign Joint 3 in inspector
    public float holdDistance = 0.4f;
    public float carryOffset = 0.2f; // How far in front of Joint 3 to hold Box 2
    public bool isHolding = false;

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (box2 != null && joint3 != null)
        {
            // Print position of joint3

            float dist = Vector3.Distance(box2.transform.position, joint3.transform.position);
            if (keyboard.spaceKey.isPressed && dist < holdDistance)
            {
                // Teleport Box 2 in front of Joint 3
                Vector3 inFront = joint3.transform.position + joint3.transform.up * carryOffset;
                box2.transform.position = inFront;
                isHolding = true;
            }
            else
            {
                isHolding = false;
            }
        }

    }

}