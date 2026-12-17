


using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SplashScreenController : MonoBehaviour
{
    [Header("Loading UI")]
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private TMP_Text loadingPercentage;
    [SerializeField] private TMP_Text loadingMessage;

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName = "MainMenu";
    [SerializeField] private float minimumLoadingTime = 5f;

    private void Start()
    {
        StartCoroutine(LoadMainMenu());
    }

    private IEnumerator LoadMainMenu()
    {
        // Always start the loading UI at 0%.
        UpdateLoadingUI(0f);

        if (loadingMessage != null)
            loadingMessage.text = "LOADING...";

        // Allow the initial 0% state to appear on screen.
        yield return null;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(nextSceneName);

        if (operation == null)
        {
            Debug.LogError("Unable to load scene: " + nextSceneName);

            if (loadingMessage != null)
                loadingMessage.text = "Loading failed!";

            yield break;
        }

        operation.allowSceneActivation = false;

        float elapsedTime = 0f;
        float displayedProgress = 0f;

        float loadingSpeed = 1f / Mathf.Max(minimumLoadingTime, 0.1f);

        while (operation.progress < 0.9f ||
               elapsedTime < minimumLoadingTime ||
               displayedProgress < 0.999f)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float actualProgress =
                Mathf.Clamp01(operation.progress / 0.9f);

            // Smoothly update the displayed progress.
            displayedProgress = Mathf.MoveTowards(
                displayedProgress,
                actualProgress,
                loadingSpeed * Time.unscaledDeltaTime
            );

            UpdateLoadingUI(displayedProgress);

            yield return null;
        }

        UpdateLoadingUI(1f);

        if (loadingMessage != null)
            loadingMessage.text = "Ready!";

        yield return new WaitForSecondsRealtime(0.5f);

        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }
    }

    private void UpdateLoadingUI(float progress)
    {
        if (loadingBarFill != null)
            loadingBarFill.fillAmount = progress;

        if (loadingPercentage != null)
            loadingPercentage.text =
                Mathf.RoundToInt(progress * 100f) + "%";
    }
}

