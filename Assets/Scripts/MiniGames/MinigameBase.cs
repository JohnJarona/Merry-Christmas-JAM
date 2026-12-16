using UnityEngine;
namespace Minigames
{
    public abstract class MinigameBase : MonoBehaviour
    {
        protected abstract bool WinCondition();
        public void SetActive(bool value)
        {
            gameObject.SetActive(value);
        }
        public void CheckWinCond()
        {
            if (WinCondition())
            {
                EndMinigame();
            }
        }
        private void EndMinigame()
        {
            SetActive(false);
            MinigamesManager.Instance.ExitMiniGame();
        }
    }
}