using UnityEngine;
using UnityEngine.InputSystem;

public class ColTrigger : MonoBehaviour
{
    [SerializeField] private GameObject _pressKeyObj;
    private bool _canActivate;
    private bool _isMgActive;
    [SerializeField] private ColliderChanger _colliderChanger;
    private void OnValidate()
    {
    }
    private void Start()
    {
        _pressKeyObj.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("PlayerTag"))
            SetActivePressKey(true);
    }
    private void OnTriggerExit2D(Collider2D collider)
    {
        if (_isMgActive) return;

        if (collider.CompareTag("PlayerTag"))
            SetActivePressKey(false);
    }
    private void Update()
    {
        if (!_canActivate) return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            _colliderChanger.ChangeColl();
        }
    }
    private void SetActivePressKey(bool value)
    {
        _canActivate = value;
        _pressKeyObj.SetActive(value);
    }
}
