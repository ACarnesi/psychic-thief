using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class GUIManager : MonoBehaviour {

	public Image image; 

	PlayerVisibility playerVis;

	void Start()
	{
		playerVis = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerVisibility>();
	}

	void Update()
	{
		Color color = new Color(playerVis.PlayerVis/255, playerVis.PlayerVis/255, playerVis.PlayerVis/255);
		image.color = color;
	}
}
