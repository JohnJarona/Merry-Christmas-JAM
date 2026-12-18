using UnityEngine;

public class ColliderChanger : MonoBehaviour
{
    [SerializeField] private GameObject firstCollider;
    [SerializeField] private GameObject secondCollider;

    public void ChangeColl()
    {
        firstCollider.SetActive(!firstCollider.activeSelf);
        secondCollider.SetActive(!secondCollider.activeSelf);
    }
}
