using UnityEngine;
using UnityEngine.UI;

public class FPSDisplay : MonoBehaviour
{
    public int avgFrameRate;
    public Text display_Text;
    private float _timer;
    [SerializeField] private float _hudRefreshRate = 1f;

    public void Update()
    {
        int fps = (int)(1f / Time.unscaledDeltaTime);
        display_Text.text = fps.ToString();
        _timer = Time.unscaledTime + _hudRefreshRate;
    }
}
