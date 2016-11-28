using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class GUIManager : MonoBehaviour {

	public Slider visibilitySlider; 
	public Image sliderFill;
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
		if(Time.timeScale == 1)
		{
			thisShade = Mathf.Lerp (visibilitySlider.value, playerVis.PlayerVis, Time.deltaTime * 2);
			if(!float.IsNaN(thisShade))
			{
				visibilitySlider.value = thisShade;
			}
		}
	}
}
