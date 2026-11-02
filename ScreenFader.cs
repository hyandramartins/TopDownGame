using System.Threading.Tasks;
using Cinemachine;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    [SerializeField] private CinemachineVirtualCamera virtualCamera;

    private CinemachineFramingTransposer framingTransposer;
    private Vector3 originalDamping;

    public void Awake ()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);
        
        framingTransposer = virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
        originalDamping = new Vector3(framingTransposer.m_XDamping, framingTransposer.m_YDamping, framingTransposer.m_ZDamping);
    }

    async Task Fade(float targetTransparency)
    {
        float start = canvasGroup.alpha, t = 0;

        while(t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, targetTransparency, t / fadeDuration);
            await Task.Yield();
        }
        canvasGroup.alpha = targetTransparency;
    }

    public async Task FadeOut()
    {
        await Fade(1);
        SetDamping(Vector3.zero);
    }

    public async Task FadeIn()
    {
        await Fade(0);
        SetDamping(originalDamping);
    }

    void SetDamping(Vector3 damping)
    {
        if(!framingTransposer) return;
        framingTransposer.m_XDamping = damping.x;
        framingTransposer.m_YDamping = damping.y;
        framingTransposer.m_ZDamping = damping.z;
    }
}
