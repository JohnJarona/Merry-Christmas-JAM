using Minigames;
using UnityEngine;

public class MinigamesManager : Singleton<MinigamesManager>
{
    [SerializeField] private GameObject _minigamesBg;
    private MinigameBase _currentMg;
    public void StartMinigame(MinigameBase minigame)
    {
        _currentMg = minigame;
        minigame.SetActive(true);
        _minigamesBg.SetActive(true);
    }
    public void ExitMiniGame()
    {
        PlayerControl.Instance.SetCanWalk(true);
        _currentMg.SetActive(false);
        _minigamesBg.SetActive(false);
    }
}
