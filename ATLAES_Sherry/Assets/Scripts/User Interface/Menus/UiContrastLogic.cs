using UnityEngine;
using UnityEngine.UI;

public class UiContrastLogic : MonoBehaviour
{
    [SerializeField] UserData userData = null;

    private Image alphaMask = null;

    private byte defaultAlpha;
    private byte curAlpha;

    private void Awake()
    {
        alphaMask = GetComponent<Image>();
        defaultAlpha = (byte)(alphaMask.color.a * 255);
        curAlpha = defaultAlpha;
    }

    private void Start()
    {
        UpdateAlpha();
    }
    private void Update()
    {
        UpdateAlpha(); // convert to a delegate / event 
    }

    private void UpdateAlpha()
    {
        byte alpha = userData.GetUIAlphaMask();
        if (alpha != curAlpha && alpha > defaultAlpha)
        {
            Color32 colour = alphaMask.color;
            alphaMask.color = new Color32(colour.r, colour.g, colour.b, alpha);
            curAlpha = alpha;
        }
    }
}
