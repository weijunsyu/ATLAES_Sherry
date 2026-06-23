using UnityEngine;

public class SingleplayerMenuLogic : MonoBehaviour
{
    [Header("Save data")]
    [SerializeField] private SingleplayerData singleplayerData = null;

    [Header("Primary Panel")]
    [SerializeField] private GameObject hunterModeTab = null;

    [Header("Sub Panels")]
    [SerializeField] private Canvas adventureCanvas = null;
    [SerializeField] private Canvas preyCanvas = null;
    [SerializeField] private Canvas hunterCanvas = null;
    [SerializeField] private Canvas trainingCanvas = null;

    private SceneLoader sceneLoader = null;

    private void Awake()
    {
        sceneLoader = FindObjectOfType<MasterManager>().GetComponentInChildren<SceneLoader>();
        EnableAdventure();
    }

    private void Start()
    {
        if(singleplayerData.GetMaxProgression() != -1)
        {
            hunterModeTab.SetActive(false);
        }
        else
        {
            hunterModeTab.SetActive(true);
        }
    }

    public void GoBack()
    {
        sceneLoader.LoadSceneByIndex(0);
    }

    public void LoadScene(int index)
    {
        sceneLoader.LoadSceneByIndex(index);
    }

    public void EnableAdventure()
    {
        DisableAllSubPanels();
        adventureCanvas.enabled = true;
    }
    public void EnablePrey()
    {
        DisableAllSubPanels();
        preyCanvas.enabled = true;
    }
    public void EnableHunter()
    {
        DisableAllSubPanels();
        hunterCanvas.enabled = true;
    }
    public void EnableTraining()
    {
        DisableAllSubPanels();
        trainingCanvas.enabled = true;
    }
    private void DisableAllSubPanels()
    {
        adventureCanvas.enabled = false;
        preyCanvas.enabled = false;
        hunterCanvas.enabled = false;
        trainingCanvas.enabled = false;
    }
}
