using System.Collections.Generic;
using Minigames;
using UnityEngine;

public class MinigamesManager : Singleton<MinigamesManager>
{
    [SerializeField] private List<MinigameBase> _allMinigames;
    public bool IsDoneAllMgs;
    private void CheckMinigamesCompleted()
    {
        IsDoneAllMgs = true;
        foreach(MinigameBase mg in _allMinigames)
        {
            if (!mg.IsCompleted)
            {
                IsDoneAllMgs = false;
                break;
            }
        }
    }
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
        _minigamesBg.SetActive(false);
        CheckMinigamesCompleted();
    }
}
