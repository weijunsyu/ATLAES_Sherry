using UnityEngine;
using UnityEngine.Tilemaps;

public class GameplayContrastLogic : MonoBehaviour
{
    private const string TAG = "Gameplay Contrast Layer";
    private const byte ALPHA_MAX = 255;

    [SerializeField] UserData userData = null;

    private Tilemap[] tilemapsList;
    private SpriteRenderer[] spritesList;
    private byte curAlpha;

    private void Awake()
    {
        tilemapsList = GetComponentsInChildren<Tilemap>();
        spritesList = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        ToggleAlphaMask();
    }
    private void Update()
    {
        ToggleAlphaMask(); // Convert to a delegate / event
    }

    private void ToggleAlphaMask()
    {
        byte alpha = userData.GetGameplayAlphaMask();

        if (alpha != curAlpha)
        {
            byte alphaValue = InvertAlphaValue(alpha);

            foreach (Tilemap tilemap in tilemapsList)
            {
                if (tilemap.CompareTag(TAG))
                {
                    Color32 colour = tilemap.color;
                    tilemap.color = new Color32(colour.r, colour.g, colour.b, alphaValue);
                }
            }

            foreach (SpriteRenderer sprite in spritesList)
            {
                if (sprite.CompareTag(TAG))
                {
                    Color32 colour = sprite.color;
                    sprite.color = new Color32(colour.r, colour.g, colour.b, alphaValue);
                }
            }
            curAlpha = alpha;
        }
    }

    private byte InvertAlphaValue(byte alphaValue)
    {
        return (byte)(ALPHA_MAX - alphaValue);
    }
}
