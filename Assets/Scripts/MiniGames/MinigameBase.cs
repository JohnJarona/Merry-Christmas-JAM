using UnityEngine;
namespace Minigames
{
    public abstract class MinigameBase : MonoBehaviour
    {
        public void SetActive(bool value)
        {
            gameObject.SetActive(value);
        }
    }
}