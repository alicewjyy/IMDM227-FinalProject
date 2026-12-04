using UnityEngine;
using UnityEngine.UI;

public class LightUI : MonoBehaviour
{
    public Image[] lightCircles;

    public Light playerLight;

    public Color activeColor = Color.yellow;
    public Color inactiveColor = Color.gray;

    private void Update()
    {
        if (playerLight == null || lightCircles == null)
            return;

        float intensity = playerLight.intensity;

        // Calculate active circles
        int activeCount = Mathf.Clamp(
            Mathf.RoundToInt((intensity - 0.1f) / 0.2f),
            0,
            10
        );

        // Update circle colors
        for (int i = 0; i < lightCircles.Length; i++)
        {
            if (lightCircles[i] != null)
            {
                lightCircles[i].color =
                    i < activeCount ? activeColor : inactiveColor;
            }
        }
    }
}
