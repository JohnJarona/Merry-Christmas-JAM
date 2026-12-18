using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Minigames.NewYearTree
{
    public sealed class MgNewYearTree : MinigameBase
    {
        [SerializeField] private RectTransform _boxRect;
        [SerializeField] private RectTransform _treeRect;
        [SerializeField] private Toy _toyPrefab;
        [SerializeField] private Transform _toysRoot;
        [SerializeField] private int _toysNeedToPlace = 5;
        [SerializeField] private TMP_Text _toysCounterText;
        [SerializeField] private SpriteRenderer tree;
        [SerializeField] private Sprite newtree;
        private bool _isHoldingToy;
        private Toy _holdingToy;
        private int _toysPlaced;
        private void Awake()
        {
            UpdateToysCount();
        }
        private void UpdateToysCount()
        {
            _toysCounterText.text = $"{_toysPlaced}/{_toysNeedToPlace}";
        }
        public void Update()
        {
            if (Mouse.current != null)
            {
                Vector2 mpos = Mouse.current.position.ReadValue();
                if (!_isHoldingToy)
                {
                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        if (RectTransformUtility.RectangleContainsScreenPoint(_boxRect, mpos))
                        {
                            _holdingToy = GameObject.Instantiate(_toyPrefab, _toysRoot);
                            _holdingToy.PickUp();
                            _isHoldingToy = true;
                        }
                    }
                }
                else if (Mouse.current.leftButton.wasReleasedThisFrame)
                {
                    if (RectTransformUtility.RectangleContainsScreenPoint(_treeRect, mpos))
                    {
                        Destroy(_holdingToy.gameObject);
                        _toysPlaced++;
                        UpdateToysCount();
                        CheckWinCond();
                    }
                    _isHoldingToy = false;
                }
            }
        }
        protected override bool WinCondition()
        {
            if (_toysPlaced == _toysNeedToPlace)
            {
                tree.sprite = newtree;
            }
            return _toysPlaced == _toysNeedToPlace;
        }
    }
}
