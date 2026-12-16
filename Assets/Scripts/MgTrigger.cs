using Minigames;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class MgTrigger : MonoBehaviour
{
    [SerializeField] private GameObject _pressKeyObj;
    [SerializeField] private MinigameBase _myMinigame;
    private bool _canActivate;
    private bool _isMgActive;
    private void OnValidate()
    {
        if (_myMinigame != null)
        {
            gameObject.name = $"MgTrigger_({_myMinigame.GetType().Name})";
        }
    }
    private void Start()
    {
        _pressKeyObj.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (_isMgActive) return;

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
            _isMgActive = true;
            SetActivePressKey(false);
            MinigamesManager.Instance.StartMinigame(_myMinigame);
        }
    }
    private void SetActivePressKey(bool value)
    {
        _canActivate = value;
        _pressKeyObj.SetActive(value);
    }
}