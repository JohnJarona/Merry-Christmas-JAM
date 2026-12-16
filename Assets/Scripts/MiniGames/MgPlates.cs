using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Minigames
{

    public sealed class MgPlates : MinigameBase
    {
    [SerializeField] private MinigamesManager m_MinigamesManager;
    [SerializeField] private Button Plate1;
    [SerializeField] private Button Plate2;
    [SerializeField] private Button Plate3;
    [SerializeField] private Button Place1;
    [SerializeField] private Button Place2;
    [SerializeField] private Button Place3;
    private Button CurPlate = null;
    private Button CurPlace = null;
    private int Score;
    private Button empty;
    private bool tried = false;
    private PlateSc curSc;

    private void Awake()
    {
        empty = new GameObject("Empty").AddComponent<Button>();
        CurPlace = empty;
        CurPlate = empty;
        Plate1.onClick.AddListener(() => SetPlate(Plate1, Place1));
        Plate2.onClick.AddListener(() => SetPlate(Plate2, Place2));
        Plate3.onClick.AddListener(() => SetPlate(Plate3, Place3));
        Place1.onClick.AddListener(() => SetPlace(Place1, Plate1));
        Place2.onClick.AddListener(() => SetPlace(Place2, Plate2));
        Place3.onClick.AddListener(() => SetPlace(Place3, Plate3));

    }

    private void SetPlate(Button thisPlate, Button needPlace)
    {
        CurPlate = thisPlate;
        thisPlate.interactable = false;
        tried = false;
        if (thisPlate.TryGetComponent(out curSc))
        {
            curSc.isDragging = true;
            tried = true;
        }
       // if (CurPlace == needPlace)
       // {
       //     Score++;
       //     needPlace.interactable = false;
       //     thisButton.isDragging = false;
       //     CurPlate = empty;
       //     CurPlace = empty;
       //     EndGame();
       // }
       // else if (CurPlace != empty && CurPlace != needPlace)
       // {
       //     CurPlate.interactable = true;
       //     CurPlace.interactable = true;
       //     CurPlate = empty;
       //     CurPlace = empty;
       //     if (tried)
       //     {
       //         thisButton.isDragging = false;
       //     }
       // }

    }

    private void SetPlace(Button thisPlace, Button needPlate)
    {
        CurPlace = thisPlace;
        thisPlace.interactable = false;
        
        if (CurPlate == needPlate)
        {
            Score++;
            needPlate.interactable = false;
            CurPlate = empty;
            CurPlace = empty;
            curSc.isDragging = false;
            tried = false;
            EndGame();
        }
        else if (CurPlate != empty && CurPlate != needPlate)
        {
            CurPlate.interactable = true;
            CurPlace.interactable = true;
            CurPlate = empty;
            CurPlace = empty;
            curSc.isDragging = false;
            tried = false;
        }
    }

    private void EndGame()
    {
        if (Score == 3)
        {
            MinigamesManager.Instance.ExitMiniGame();
        }
    }
    }
}
