using UnityEngine;
using UnityEngine.InputSystem;

public class FinalTrigger : MonoBehaviour
{
    [SerializeField] private GameObject _pressKeyObj;
    [SerializeField] private FinalCutscene _finalScr;
    private bool _canActivate;
    private bool isFinalPlaying;
    private void Start()
    {
        _pressKeyObj.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (isFinalPlaying) return;

        if (collider.CompareTag("PlayerTag") && !MinigamesManager.Instance.IsDoneAllMgs)
            SetActivePressKey(true);
    }
    private void OnTriggerExit2D(Collider2D collider)
    {
        if (isFinalPlaying) return;

        if (collider.CompareTag("PlayerTag"))
            SetActivePressKey(false);
    }
    private void Update()
    {
        if (!_canActivate) return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SetActivePressKey(false);
            PlayerControl.Instance.SetCanWalk(false);
            
            _finalScr.StartAnimation();
        }
    }
    private void SetActivePressKey(bool value)
    {
        _canActivate = value;
        _pressKeyObj.SetActive(value);
    }
}
