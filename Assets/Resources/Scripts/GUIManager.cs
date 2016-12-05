using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class GUIManager : MonoBehaviour {

	public Slider visibilitySlider; 
	public Image sliderFill, selectedAbility;
	private float thisShade;

	PlayerVisibility playerVis;

	void Start()
	{
		playerVis = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerVisibility>();
		sliderFill.color = Color.white;
		visibilitySlider.value = 0;
	}

	void FixedUpdate()
	{

//		if(Input.GetKeyUp(KeyCode.Escape))
//		{
//			if(mainMenu.gameObject.activeSelf)
//			{
//				mainMenu.gameObject.SetActive(false);
//				Time.timeScale = 1;
//			}
//			else
//			{
//				mainMenu.gameObject.SetActive(true);
//				Time.timeScale = 0;
//			}
//		}

		if(Time.timeScale == 1)
		{
			thisShade = Mathf.Lerp (visibilitySlider.value, playerVis.PlayerVis, Time.deltaTime * 2);
			if(!float.IsNaN(thisShade))
			{
				visibilitySlider.value = thisShade;
			}
		}
	}

	public void UpdateSelectedAbility(Image image)
	{
		selectedAbility = image;
	}
}
