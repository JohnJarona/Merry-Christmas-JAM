using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerControl : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _walkSpd = 1;
    public void Update()
    {
        Vector2 input = new Vector2();
        if (Keyboard.current != null)
        {
            input.x += (Keyboard.current.aKey.isPressed ? -1 : 0) + (Keyboard.current.dKey.isPressed ? 1 : 0);
            input += (Keyboard.current.wKey.isPressed ? Vector2.one : Vector2.zero) - (Keyboard.current.sKey.isPressed ? Vector2.one : Vector2.zero);
        }
        _rb.linearVelocity = input * _walkSpd;
    }
}
