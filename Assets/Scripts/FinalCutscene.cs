using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinalCutscene : MonoBehaviour
{
    [SerializeField] private Image _blackoutImg;
    [SerializeField] private Image _secondBlackoutImg;
    [SerializeField] private TextMeshProUGUI _dilText;
    [SerializeField] List<DialogueData> _dilStrings;
    [SerializeField] private AudioSource _mainSource;
    [SerializeField] private AudioSource _kurantSource;
    [SerializeField] private AudioClip _pressSnd;
    [SerializeField] private AudioClip _enterSnd;
    [SerializeField] private GameObject _spaceTutorialObj;
    private bool _isSpaceTutWas;
    public void StartAnimation()
    {
        StartCoroutine(CoFinSequence());
    }
    private IEnumerator CoFinSequence()
    {
        _blackoutImg.DOFade(1, 2f).SetEase(Ease.InCirc);
        yield return new WaitForSeconds(2f);
        _kurantSource.Play();
        yield return new WaitForSeconds(1f);
        for(int i = 0; i < _dilStrings.Count; i++)
        {
            DialogueData dilData = _dilStrings[i];
            string text = dilData.Text;
            string textConstr = "";
            foreach(char c in text)
            {
                _mainSource.PlayOneShot(_pressSnd);
                bool isSkip = false;
                textConstr += c;
                _dilText.text = textConstr;
                
                float timer = 0;
                while (timer < dilData.TimeForChars)
                {
                    if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && dilData.CanSkip)
                    {
                        isSkip = true;
                        break;
                    }
                    timer += Time.deltaTime;
                    yield return null;
                }
                if (isSkip)
                {
                    break;
                }
            }
            _dilText.text = text;
            _mainSource.PlayOneShot(_enterSnd);
            if (Keyboard.current != null) yield return new WaitUntil(() => !Keyboard.current.spaceKey.isPressed);
            if (!_isSpaceTutWas)
            {
                _spaceTutorialObj.SetActive(true);
            }
            while (true)
            {
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    break;
                }
                yield return null;
            }
            if (!_isSpaceTutWas)
            {
                _spaceTutorialObj.SetActive(false);
                _isSpaceTutWas = true;
            }
            yield return null;
        }
        _kurantSource.DOFade(0, 2f);
        _secondBlackoutImg.DOFade(1, 2f);
        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene("Menu");
    }
}
