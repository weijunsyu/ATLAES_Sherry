using UnityEngine;


/* Aspect Ratio Enforcer:
 * 
 * To correctly maintain the aspect ratio this script must be attached to the main camera.
 * A second camera must be created as a child to said main camera of which shall be called the "aspect ratio enforcer camera".
 * The "aspect ratio enforcer camera" needs to be set to "Perspective" with a "Background Type" of "Solid Color".
 * It must have a viewport rect of X:0, Y:0, W:16, H:9 with W and H corresponding to the target aspect ratio.
 * The rendering priority must be lower than the main camera.
 * The Render Type must be "Base".
 * 
 * 
 * 
 * 
 */





public class CameraLogic : MonoBehaviour
{
    [SerializeField] private Camera cam;

    private Vector2 resolution;
    private bool screenResized;

    private void Start()
    {
        // Adjust the screen size such that no matter what the physical screen size the game size will always be constant
        AdjustCameraAspectRatio(GameConstants.TARGET_ASPECT_RATIO_X, GameConstants.TARGET_ASPECT_RATIO_Y);
        screenResized = true;
        resolution = new Vector2(Screen.width, Screen.height);
    }
    private void Update()
    {
        // Change screen size dynamically as window size changes
        MaintainAspectRatio();
    }

    private void MaintainAspectRatio()
    {
        if (ScreenSizeChanged())
        {
            screenResized = false;
            resolution = new Vector2(Screen.width, Screen.height);
        }
        else
        {
            if (!screenResized)
            {
                AdjustCameraAspectRatio(GameConstants.TARGET_ASPECT_RATIO_X, GameConstants.TARGET_ASPECT_RATIO_Y);
                screenResized = true;
            }
        }
    }

    private void AdjustCameraAspectRatio(float targetWidthByRatio, float targetHeightByRatio)
    {
        float targetAspect = targetWidthByRatio / targetHeightByRatio;
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f) //add letterboxes (horizontal lines on the top and bottom)
        {
            Rect rect = cam.rect;

            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;

            cam.rect = rect;
        }
        else //add pillarboxes (vertical lines on the left and right)
        {
            float scaleWidth = 1.0f / scaleHeight;

            Rect rect = cam.rect;

            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;

            cam.rect = rect;
        }
    }

    private bool ScreenSizeChanged()
    {
        if (resolution.x != Screen.width || resolution.y != Screen.height)
        {
            return true;
        }
        return false;
    }
}
