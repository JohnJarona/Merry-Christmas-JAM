using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Minigames.NewYearTree
{
    public class Toy : DragableUI
    {
        [SerializeField] private RectTransform _mainRect;
        private bool _isFalling;
        private float _gravity;
        public List<Sprite> toyImages;
        [SerializeField] private Image _toyimage;

        private void Awake()
        {
            int rndI = 0;
            rndI = Random.Range(0, toyImages.Count);
            _toyimage.sprite = toyImages[rndI];
        }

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