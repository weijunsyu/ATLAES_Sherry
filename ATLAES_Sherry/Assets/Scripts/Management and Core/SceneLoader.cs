using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private UserData userData = null;
    [SerializeField] private Canvas loadingScreen;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI countdownTimerText;
    private double loadStartTime = 0d;
    private double loadEndTime = 0d;
    private int prevSceneIndex = -1;

    private void Awake()
    {
        loadingScreen.enabled = false;
    }
    private void Start()
    {
        countdownTimerText.text = "";
        countdownTimerText.enabled = false;
    }

    // Return the index number of the current scene
    public int GetCurrentSceneIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }
    // Load immediately the next Scene
    public void LoadNextScene()
    {
        int currentSceneIndex = GetCurrentSceneIndex();
        if ((currentSceneIndex + 1) < SceneManager.sceneCountInBuildSettings)
        {
            LoadSceneByIndex(currentSceneIndex + 1);
        }
        else
        {
            Debug.LogError("Reached end of scene list, next scene does not exist. Cannot load.");
        }
    }

    public void LoadPreviousScene()
    {
        if (prevSceneIndex > 0)
        {
            LoadSceneByIndex(prevSceneIndex);
        }
        else
        {
            LoadSceneByIndex(0);
        }
    }
    public void LoadFromEnd(int reversedIndex)
    {
        int index = SceneManager.sceneCountInBuildSettings - 1 - reversedIndex;
        LoadSceneByIndex(index);
    }
    public void LoadSceneByIndex(int index)
    {
        prevSceneIndex = GetCurrentSceneIndex();
        SceneManager.LoadScene(index);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // Functions for Async Loading of scenes:
    public void AsyncLoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if ((currentSceneIndex + 1) < SceneManager.sceneCountInBuildSettings)
        {
            AsyncLoadSceneByIndex(currentSceneIndex + 1);
        }
        else
        {
            Debug.LogError("Reached end of scene list, next scene does not exist. Cannot load.");
        }
    }
    public void AsyncLoadPreviousScene()
    {
        if (prevSceneIndex > 0)
        {
            AsyncLoadSceneByIndex(prevSceneIndex);
        }
        else
        {
            AsyncLoadSceneByIndex(0);
        }
    }
    public void AsynLoadFromEnd(int reversedIndex)
    {
        int index = SceneManager.sceneCountInBuildSettings - 1 - reversedIndex;
        AsyncLoadSceneByIndex(index);
    }
    public void AsyncLoadSceneByIndex(int index)
    {
        prevSceneIndex = GetCurrentSceneIndex();
        StartCoroutine(AsyncLoadRoutine(index));
    }

    private IEnumerator AsyncLoadRoutine(int index)
    {
        loadStartTime = MasterManager.timeInSeconds;
        loadingScreen.enabled = true;
        AsyncOperation operation = SceneManager.LoadSceneAsync(index);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            progress = (progress * (705f - 38f)) + 38f;
            progressBar.value = progress;
            yield return null;
        }
        loadEndTime = MasterManager.timeInSeconds;
        
        if (userData.GetCountdownTimer())
        {
            countdownTimerText.enabled = true;
            for (int i = GameConstants.COUNTDOWN_TIME_IN_SECONDS; i > 0; i--)
            {
                countdownTimerText.text = i.ToString();
                yield return new WaitForSecondsRealtime(1);
            }
        }

        loadingScreen.enabled = false;
    }
}
