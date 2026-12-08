using UnityEngine;

public class EndUIPopup : MonoBehaviour
{
    //adds it to inspector so UI can be dragged in
    public GameObject uiPanel;
    
    //when triggered by player, UI activates
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            uiPanel.SetActive(true);
        }
    }
}
