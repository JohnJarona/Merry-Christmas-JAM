using UnityEngine;

namespace Minigames.Plate
{
    public class Plate : DragableUI
    {
        [SerializeField] private PlateNapkin _myNapkin;
        private bool _isPlaced;
        private Vector2 _myDefaultPos;
        private void Awake()
        {
            _myDefaultPos = transform.position;
        }
        protected override void OnRelease()
        {
            if (_myNapkin.CheckPlateIn(this))
            {
                _isPlaced = true;
                transform.position = _myNapkin.transform.position;
            }
            else 
                transform.position = _myDefaultPos;
        }
        protected override bool PickUpCondition() => !_isPlaced;
    }
}