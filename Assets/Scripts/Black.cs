using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class Black : MonoBehaviour
{
    [SerializeField] private Image blackImage;
    [SerializeField] private float blackTime;

    public void startBlack()
    {
        StartCoroutine(blacking());
    }
    IEnumerator blacking()
    {
        float timer = 0;
        Color tempColor = blackImage.color;
        while (timer < blackTime)
        {
            timer += Time.deltaTime;
            tempColor.a = Mathf.Clamp01(timer / blackTime);
            blackImage.color = tempColor;
            yield return null;
        }
    }
}
