using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FinalTrigger : MonoBehaviour
{
    [SerializeField] private GameObject _pressKeyObj;
    [SerializeField] private Black startFinalObj;
    [SerializeField] private TextScript dialogue;
    [SerializeField] private List<string> dialoguelist;
    private bool _canActivate;
    private bool isFinalPlaying;
    private void Start()
    {
        _pressKeyObj.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (isFinalPlaying) return;

        if (collider.CompareTag("PlayerTag") && PlayerControl.Instance.questsCompleted == 2)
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

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && !isFinalPlaying)
        {
            isFinalPlaying = true;
            SetActivePressKey(false);
            startFinalObj.startBlack();
            PlayerControl.Instance.SetCanWalk(false);
            
            dialogue.PlayString(dialoguelist);
        }
    }
    private void SetActivePressKey(bool value)
    {
        _canActivate = value;
        _pressKeyObj.SetActive(value);
    }
}
