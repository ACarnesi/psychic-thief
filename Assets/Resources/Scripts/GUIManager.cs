using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class GUIManager : MonoBehaviour {

	public Slider visibilitySlider, enduranceSlider; 
	public Image visibilitySliderFill, enduranceSliderFill, selectedAbility;
	private float thisShade;

	PlayerVisibility playerVis;
	PsychicPowers playerPowers;

	void Start()
	{
		playerVis = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerVisibility>();
		playerPowers = GameObject.FindGameObjectWithTag("Player").GetComponent<PsychicPowers>();
		visibilitySliderFill.color = Color.white;
		visibilitySlider.value = 0;
		enduranceSliderFill.color = Color.green;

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
				enduranceSlider.value = playerPowers.Endurance;
				if (playerPowers.OverloadTime > 0)
					enduranceSliderFill.color = Color.red;
				else
					enduranceSliderFill.color = Color.green;
			}

		}
	}

	public void UpdateSelectedAbility(Sprite sprite)
	{
		selectedAbility.sprite = sprite;
	}
}
