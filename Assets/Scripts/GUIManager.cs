using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class GUIManager : MonoBehaviour {

	public Slider visibilitySlider; 
	public Image sliderFill;
	private float lastShade;
	private float thisShade;

	PlayerVisibility playerVis;

	void Start()
	{
		playerVis = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerVisibility>();
		sliderFill.color = Color.white;
		lastShade = 0;
	}

	void FixedUpdate()
	{
		thisShade = Mathf.Lerp (lastShade, playerVis.PlayerVis, Time.deltaTime * 2);
		visibilitySlider.value = thisShade;
		lastShade = thisShade;
	}
}
