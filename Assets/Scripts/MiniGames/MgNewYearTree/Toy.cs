using UnityEngine;

namespace Minigames.NewYearTree
{
    public class Toy : DragableUI
    {
        [SerializeField] private RectTransform _mainRect;
        private bool _isFalling;
        private float _gravity;
        protected override void OnRelease()
        {
            _isFalling = true;
            Destroy(gameObject, 3);
        }
        protected override void Update()
        {
            base.Update();
            if (_isFalling)
            {
                _mainRect.anchoredPosition += Vector2.down * _gravity * Time.deltaTime; 
                _gravity += Time.deltaTime * 5000;
            }
        }
        protected override bool PickUpCondition() => !_isFalling;
    }
}