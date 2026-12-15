using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MenuManager : MonoBehaviour
{
    [SerializeField] private Button _playBtn;
    [SerializeField] private Button _settingsBtn;
    [SerializeField] private Button _settingsExitBtn;
    [SerializeField] private GameObject _settingsObj;
    [SerializeField] private string _playSceneName;
    private AsyncOperation _preloadOp;
    private void Start()
    {
        _playBtn.interactable = false;
        StartCoroutine(CoPreloadScene());
        _settingsObj.SetActive(false);
    }
    private void OnEnable()
    {
        _playBtn.onClick.AddListener(OnPlayClicked);
        _settingsBtn.onClick.AddListener(OnSettingsClicked);
        _settingsExitBtn.onClick.AddListener(OnSettingsExitBtnClicked);
    }
    private void OnDisable()
    {
        if (_playBtn != null) _playBtn.onClick.RemoveListener(OnPlayClicked);
        if (_settingsBtn != null) _settingsBtn.onClick.RemoveListener(OnSettingsClicked);
        if (_settingsExitBtn != null) _settingsExitBtn.onClick.RemoveListener(OnSettingsExitBtnClicked);
    }
    private IEnumerator CoPreloadScene()
    {
        _preloadOp = SceneManager.LoadSceneAsync(_playSceneName, LoadSceneMode.Single);
        _preloadOp.allowSceneActivation = false;
        while (_preloadOp.progress < 0.9f)
        {
            yield return null;
        }
        _playBtn.interactable = true;
    }
    private void OnSettingsExitBtnClicked()
    {
        _settingsObj.SetActive(false);
    }
    private void OnSettingsClicked()
    {
        _settingsObj.SetActive(true);
    }
    private void OnPlayClicked()
    {
        _playBtn.interactable = false;
        _preloadOp.allowSceneActivation = true;
    }
}
