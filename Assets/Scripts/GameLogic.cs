using UnityEngine;
using UnityEngine.InputSystem;

public class GameLogic : MonoBehaviour
{
    public Transform cube;
    public Transform goal;
    public Clipper clipperScript; 

    // Semisphere parameters
    public Vector3 semisphereCenter = Vector3.zero;
    public float semisphereRadius = 1.75f;
    public float minHeight = 1.7f; // Minimum height above base

    void Update()
    {
        // Check for R key press to manually teleport
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.isPressed)
        {
            TeleportCubeAndGoal();
        }

        if (IsCubeInGoal())
        {
            TeleportCubeAndGoal();
        }
    }

    bool IsCubeInGoal()
    {
        // Simple distance check, adjust as needed for your setup
        float threshold = 0.5f;
        bool isHolding = clipperScript != null ? clipperScript.isHolding : false;
        if (isHolding) return false; // Don't count as in goal if holding the cube
        return Vector3.Distance(cube.position, goal.position) < threshold;
    }

    void TeleportCubeAndGoal()
    {
        cube.position = RandomSemispherePosition();
        goal.position = RandomSemispherePosition();
    }

    Vector3 RandomSemispherePosition()
    {
        // Random angle in [0, pi] for semisphere
        float theta = Random.Range(0f, Mathf.PI);
        // Random angle in [0, 2pi] for rotation around vertical axis
        float phi = Random.Range(0f, 2f * Mathf.PI);
        // Random radius between minHeight and semisphereRadius
        float r = Random.Range(minHeight, semisphereRadius);

        // Spherical to Cartesian conversion
        float x = r * Mathf.Sin(theta) * Mathf.Cos(phi);
        float y = r * Mathf.Cos(theta);
        float z = r * Mathf.Sin(theta) * Mathf.Sin(phi);

        // Only allow positions above minHeight
        if (y < minHeight)
            y = minHeight;

        return semisphereCenter + new Vector3(x, y, z);
    }
}