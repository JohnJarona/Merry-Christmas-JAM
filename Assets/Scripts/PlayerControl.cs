using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class PlayerControl : Singleton<PlayerControl>
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private SpriteRenderer _mainSprRe;
    [SerializeField] private float _walkSpd = 5;
    [SerializeField] private Sprite _sprSide;
    [SerializeField] private Sprite _sprUp;
    [SerializeField] private Sprite _sprDown;
    [SerializeField] private Animator _animator;
    private bool _canWalk = true;
    public void SetCanWalk(bool value)
    {
        _canWalk = value;
    }
    private void Update()
    {
        if (!_canWalk)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        } 
        Vector2 input = new Vector2();
        if (Keyboard.current != null)
        {
            input.x += (Keyboard.current.dKey.isPressed ? 1 : 0) + (Keyboard.current.aKey.isPressed ? -1 : 0);
            input.y += (Keyboard.current.wKey.isPressed ? 1 :0) + (Keyboard.current.sKey.isPressed ? -1 : 0);
            if (input != Vector2.zero)
            {
                if (input.y == 0)
                {
                    _animator.Play("go2");
                }
                else if (input.y > 0)
                {
                    _animator.Play("Go2Up");
                }
            //    else
            //    {
            //        _mainSprRe.sprite = _sprDown;
            //    }
                if (input.x != 0)
                {
                    _mainSprRe.flipX = input.x < 0;
                }
            }
            else
            {
                _animator.Play("idle");
            }

            if (Keyboard.current.f12Key.isPressed)
            {
                SceneManager.LoadScene(0);
            }
        }
        _rb.linearVelocity = Vector2.ClampMagnitude(input, 1) * _walkSpd;
    }
}
