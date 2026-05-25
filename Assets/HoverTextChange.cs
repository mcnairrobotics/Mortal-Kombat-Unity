using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class HoverTextChange : MonoBehaviour
{
	public GameObject display;
	public Image charImage;
	public Sprite thisChar;
	public Text myText;
	private GameObject lastGameObject;
	void Update()
    {
		if(lastGameObject != EventSystem.current.currentSelectedGameObject && EventSystem.current.currentSelectedGameObject == gameObject)
        {
			myText.text = name;
			//charImage.sprite = thisChar;
			gameObject.GetComponent<AudioSource>().Play();
			display.SetActive(true);
			
        }
        else if(EventSystem.current.currentSelectedGameObject != gameObject)
        {
			display.SetActive(false);
		}
		lastGameObject = EventSystem.current.currentSelectedGameObject;

	}
	//public void OnPointerEnter(PointerEventData eventData)
	//{
		
	//}

	//public void OnPointerExit(PointerEventData eventData)
	//{
		
	//}
}
