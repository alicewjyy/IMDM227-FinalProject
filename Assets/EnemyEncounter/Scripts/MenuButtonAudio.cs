
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonAudio : MonoBehaviour,
    ISelectHandler, IPointerEnterHandler
{
    // menu selection sound
    public AudioSource menuAudio;

    public void OnSelect(BaseEventData eventData)
    {
        // play sound when button is selected
        if (menuAudio != null)
        {
            menuAudio.Play();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // select button when mouse hovers over it
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                gameObject
            );
        }
    }
}
