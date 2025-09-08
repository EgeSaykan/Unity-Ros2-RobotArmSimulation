using UnityEngine;
using ROS2;
// using ROS2.Utils;
using std_msgs.msg;
using UnityEngine.InputSystem;

public class Ros2Talker : MonoBehaviour
{
    public Transform cube;
    public Transform clipper;
    public Transform goal;
    public Clipper clipperScript; 

    private ROS2UnityComponent ros2Unity;
    private ROS2Node ros2Node;
    private IPublisher<String> state_pub;

    void Start()
    {
        ros2Unity = GetComponent<ROS2UnityComponent>();
        if (ros2Unity == null)
        {
            Debug.LogError("ROS2UnityComponent not found on this GameObject. Please add it.");
        }
    }

    void Update()
    {
        if (ros2Unity != null && ros2Unity.Ok())
        {
            if (ros2Node == null)
            {
                ros2Node = ros2Unity.CreateNode("Ros2TalkerGameUpdate");
                state_pub = ros2Node.CreatePublisher<String>("unity_state");
            }

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            // Get positions
            Vector3 cubePos = cube != null ? cube.position : Vector3.zero;
            Vector3 clipperPos = clipper != null ? clipper.position : Vector3.zero;
            Vector3 goalPos = goal != null ? goal.position : Vector3.zero;

            // Get key states
            bool w = keyboard.wKey.isPressed;
            bool a = keyboard.aKey.isPressed;
            bool s = keyboard.sKey.isPressed;
            bool d = keyboard.dKey.isPressed;
            bool up = keyboard.upArrowKey.isPressed;
            bool left = keyboard.leftArrowKey.isPressed;
            bool down = keyboard.downArrowKey.isPressed;
            bool right = keyboard.rightArrowKey.isPressed;
            bool space = keyboard.spaceKey.isPressed;

            bool isHolding = clipperScript != null ? clipperScript.isHolding : false;

            // Compose message
            string msgStr = $"cube:({cubePos.x:F2},{cubePos.y:F2},{cubePos.z:F2})," +
                            $"clipper:({clipperPos.x:F2},{clipperPos.y:F2},{clipperPos.z:F2})," +
                            $"goal:({goalPos.x:F2},{goalPos.y:F2},{goalPos.z:F2})," +
                            $"isHolding:{isHolding}," +
                            $"w:{w},a:{a},s:{s},d:{d},up:{up},left:{left},down:{down},right:{right},space:{space}";
            String msg = new String();
            msg.Data = msgStr;
            state_pub.Publish(msg);
        }
    }
}
