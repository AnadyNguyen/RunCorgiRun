using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInput : MonoBehaviour
{
    public Corgi corgi;
    public PoopPlacer PoopPlacer;
    
    public void Update()
    {
        // get the buttons pressed
        Keyboard keyboard = Keyboard.current;

        if (keyboard.wKey.isPressed)
        {
            corgi.MoveManually(Vector2.up);
        }   
        if (keyboard.sKey.isPressed)
        {
            corgi.MoveManually(Vector2.down);
        }
        if (keyboard.aKey.isPressed)
        {
            corgi.MoveManually(Vector2.left);
        }
        if (keyboard.dKey.isPressed)
        {
            corgi.MoveManually(Vector2.right);
        }

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            PoopPlacer.Place(corgi.GetPosition());
        }
    }
}