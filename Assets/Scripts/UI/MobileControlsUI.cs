using UnityEngine;

public class MobileControlsUI : MonoBehaviour
{
    public static MobileControlsUI Instance;

    [SerializeField] private bool mobileDebug;

    private void Awake()
    {
        Instance = this;

        gameObject.SetActive(GetShowControls());
    }

    public bool GetShowControls()
    {
        if (Application.isMobilePlatform)
        {
            return true;
        }
        else
        {
            if (mobileDebug)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
