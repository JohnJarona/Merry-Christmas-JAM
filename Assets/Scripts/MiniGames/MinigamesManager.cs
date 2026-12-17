using Minigames;
using UnityEngine;

public class MinigamesManager : Singleton<MinigamesManager>
{
    [SerializeField] private GameObject _minigamesBg;
    public void StartMinigame(MinigameBase minigame)
    {
        PlayerControl.Instance.SetCanWalk(false);
        minigame.SetActive(true);
        _minigamesBg.SetActive(true);
    }
    public void ExitMiniGame()
    {
        PlayerControl.Instance.SetCanWalk(true);
        PlayerControl.Instance.questsCompleted++;
        _minigamesBg.SetActive(false);
    }
}
