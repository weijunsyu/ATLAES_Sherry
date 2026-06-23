using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FrameratePhysicsAdjuster : MonoBehaviour
{

    [SerializeField] private UserData userData = null;

    private Rigidbody2D body = null;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        if (userData.GetVSync())
        {
            body.interpolation = RigidbodyInterpolation2D.None;
        }
        else
        {
            float fps = userData.GetTargetFPS();

            if (fps <= GameConstants.PHYSICS_FPS && fps > 0)
            {
                body.interpolation = RigidbodyInterpolation2D.None;
            }
            else
            {
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
            }
        }
    }
}
