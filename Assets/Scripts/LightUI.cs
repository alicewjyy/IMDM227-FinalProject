using UnityEngine;
using UnityEngine.UI;

public class LightUI : MonoBehaviour
{
    public Image[] lightCircles;

    public Light playerLight;

    // set color
	public Color activeColor = Color.yellow;
    public Color inactiveColor = Color.gray;

    private void Update()
    {
        float intensity = playerLight.intensity;

        // determine the number of lit circles based on light intensity
        int activeCount = Mathf.Clamp(
            Mathf.RoundToInt((intensity - 0.1f) / 0.2f),0,10
        );

        // update circle colors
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
