using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TextScript : MonoBehaviour
{
    private string text;
    [SerializeField] private TextMeshProUGUI textMesh;
    private string textGoal = "";
    [SerializeField] private float timeForSymbol;
    
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && textMesh.text != textGoal)
        {
            textMesh.text = textGoal;
            StopCoroutine(PlayText());
        }
        else if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && textMesh.text == textGoal)
        {
            textGoal = "";
            textMesh.text = textGoal;
        }
    }

    public void PlayString(string inputString)
    {
        Debug.Log(inputString);
        textGoal = inputString;
        textMesh.text = "";
        StartCoroutine(PlayText());
    }

    IEnumerator PlayText()
    {
        while (textMesh.text.Length < textGoal.Length)
        {
            Debug.Log(textMesh.text);
            textMesh.text += textGoal[textMesh.text.Length];
            yield return new WaitForSeconds(timeForSymbol);
        }
        
    }
}
