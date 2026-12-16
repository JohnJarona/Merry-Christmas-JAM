using System.Collections.Generic;
using UnityEngine;

namespace Minigames.Plate
{
    public sealed class MgPlates : MinigameBase
    {
        [SerializeField] private List<PlateNapkin> _allNapkins;
        protected override bool WinCondition()
        {
            foreach(PlateNapkin napkin in _allNapkins)
            {
                if (!napkin.IsSolved) return false;
            }
            return true;
        }
    }
}
