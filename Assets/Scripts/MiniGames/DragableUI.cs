using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DragableUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Canvas _canvas;
    private bool _isDragging;
    private bool _isHover;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHover = true;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        _isHover = false;
    }
    public void PickUp()
    {
        _isDragging = true;
        _canvasGroup.blocksRaycasts = false;
        _canvas.overrideSorting = true;
        SnapToMousePos();
    }
    protected virtual void Update()
    {
        if (_isHover)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && PickUpCondition())
            {
                PickUp();
            }
        }
        if (_isDragging)
        {
            SnapToMousePos();
            if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
            {
                _canvas.overrideSorting = false;
                _canvasGroup.blocksRaycasts = true;
                _isDragging = false;
                OnRelease();
            }
        }
    }
    public void SnapToMousePos()
    {
        transform.position = Mouse.current.position.ReadValue();
    }
    protected virtual void OnRelease() { }
    protected virtual bool PickUpCondition() => true;
}