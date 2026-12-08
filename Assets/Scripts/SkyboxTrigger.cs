using UnityEngine;

public class SkyboxTrigger : MonoBehaviour
{
    public Material targetSkybox;
    //upon collision
    private void OnTriggerEnter(Collider other)
    {
        //if thing colliding has player tag and if there is skybox to change to
        if(other.CompareTag("Player") && targetSkybox != null)
        {
            //if the current skybox is not the target, then it will change to target
            if (RenderSettings.skybox != targetSkybox)
            {
                RenderSettings.skybox = targetSkybox;
            }
        }
    }
}