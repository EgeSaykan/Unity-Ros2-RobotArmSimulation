using UnityEngine;
using UnityEngine.InputSystem;

public class RoboticArmController : MonoBehaviour
{
    public Transform baseCube;
    public Transform armJoint1;
    public Transform armJoint2;
    public float baseRotationSpeed = 30f;
    public float armRotationSpeed = 30f;
    private float arm1x = 0f;
    private float arm2x = 0f;





    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Reset rotations if 'r' key is pressed
        if (keyboard.rKey.isPressed)
        {
            var armJoint2Euler = armJoint2.eulerAngles;
            var armJoint1Euler = armJoint1.eulerAngles;
            armJoint2.eulerAngles = new Vector3(0, armJoint2Euler.y, armJoint2Euler.z);
            armJoint1.eulerAngles = new Vector3(0, armJoint1Euler.y, armJoint1Euler.z);
            arm2x = 0f;
        }

        // Rotate base around Y axis (hemisphere movement)
        if (keyboard.dKey.isPressed)
            armJoint1.Rotate(Vector3.up, baseRotationSpeed * Time.deltaTime, Space.World);
        if (keyboard.aKey.isPressed)
            armJoint1.Rotate(Vector3.up, -baseRotationSpeed * Time.deltaTime, Space.World);
        if (keyboard.wKey.isPressed && arm1x < 60 && arm1x >= -45)
        {
            arm1x += armRotationSpeed * Time.deltaTime;
            armJoint1.Rotate(Vector3.right, armRotationSpeed * Time.deltaTime);
        }
        if (keyboard.sKey.isPressed && arm1x < 65 && arm1x > -40)
        {
            arm1x -= armRotationSpeed * Time.deltaTime;
            armJoint1.Rotate(Vector3.right, -armRotationSpeed * Time.deltaTime);
        }

        if (keyboard.rightArrowKey.isPressed)
            armJoint2.Rotate(Vector3.up, armRotationSpeed * Time.deltaTime, Space.World);
        if (keyboard.leftArrowKey.isPressed)
            armJoint2.Rotate(Vector3.up, -armRotationSpeed * Time.deltaTime, Space.World);
        if (keyboard.upArrowKey.isPressed && arm2x < 70 && arm2x >= -45)
        {
            arm2x += armRotationSpeed * Time.deltaTime;
            armJoint2.Rotate(Vector3.right, armRotationSpeed * Time.deltaTime);
        }
        if (keyboard.downArrowKey.isPressed && arm2x < 75 && arm2x > -40)
        {
            arm2x -= armRotationSpeed * Time.deltaTime;
            armJoint2.Rotate(Vector3.right, -armRotationSpeed * Time.deltaTime);
        }
        
        
    }
}