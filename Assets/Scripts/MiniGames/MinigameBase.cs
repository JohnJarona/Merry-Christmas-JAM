using UnityEngine;
namespace Minigames
{
    public abstract class MinigameBase : MonoBehaviour
    {
        public bool IsCompleted { get; private set; }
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
            IsCompleted = true;
            SetActive(false);
            MinigamesManager.Instance.ExitMiniGame();
        }
    }
}