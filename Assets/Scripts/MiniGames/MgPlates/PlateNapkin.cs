using UnityEngine;

namespace Minigames.Plate
{
    public class PlateNapkin : MonoBehaviour
    {
        [SerializeField] private MgPlates _myMinigame;
        [SerializeField] private RectTransform _mainRect;
        public bool IsSolved { get; private set; }
        public bool CheckPlateIn(Plate plate)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(_mainRect, plate.transform.position))
            {
                IsSolved = true;
                _myMinigame.CheckWinCond();
                return true;
            }
            return false;
        }
    }
}