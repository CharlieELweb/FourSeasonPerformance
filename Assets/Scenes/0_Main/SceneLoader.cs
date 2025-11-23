using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    public static SceneLoader Instance {get; private set;}
    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            canvasGroup = GetComponent<CanvasGroup>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    IEnumerator TransitionToSceneByName(string sceneName)
    {
        canvasGroup.DOFade(1, 1f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(sceneName);
        canvasGroup.DOFade(0, 1f);
    }

    public void LoadSceneByName(string sceneName)
    {
        StartCoroutine(TransitionToSceneByName(sceneName));
    }
}
