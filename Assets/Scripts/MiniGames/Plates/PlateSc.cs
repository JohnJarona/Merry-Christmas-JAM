using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(Image))]
public class PlateSc : MonoBehaviour
{
    public bool isDragging = false;
    public Vector2 dragStartPos;
    private Image _button;
    private Canvas _canvas;
    private void Awake()
    {
        _button = GetComponent<Image>();
        _canvas = GetComponent<Canvas>();
        dragStartPos = transform.position;
    }

    private void Update()
    {
        if (isDragging)
        {
            _canvas.overrideSorting = true;
            _button.raycastTarget = false;
            gameObject.transform.position = Mouse.current.position.ReadValue() ;
        }
        else
        {
            
            _canvas.overrideSorting = false;
            _button.raycastTarget = true;
            transform.position = dragStartPos;
        }
    }
}
