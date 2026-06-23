using UnityEngine;

public class SingleplayerSaveLogic : MonoBehaviour
{
    [SerializeField] private SingleplayerData singleplayerData = null;

    private void Awake()
    {
        singleplayerData.LoadSaves();
    }
}
