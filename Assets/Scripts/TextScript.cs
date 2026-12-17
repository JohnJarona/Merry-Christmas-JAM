using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TextScript : MonoBehaviour
{
    private string text;
    [SerializeField] private TextMeshProUGUI textMesh;
    private string textGoal = "";
    [SerializeField] private float timeForSymbol;
    private List<string> texts;
    private int textIndex = 0;
    
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && textMesh.text != textGoal)
        {
            textMesh.text = textGoal;
            StopCoroutine(PlayText());
        }
        else if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && textMesh.text == textGoal)
        {
            if (textIndex < texts.Count - 1)
            {
                textIndex++;
                textGoal = texts[textIndex];
                textMesh.text = "";
                StartCoroutine(PlayText());
            }
            else
            {
                textGoal = "";
                textMesh.text = textGoal;
            }
        }
    }

    public void PlayString(List<string> inputString)
    {
        texts = inputString;
        Debug.Log(inputString);
        textGoal = inputString[0];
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
