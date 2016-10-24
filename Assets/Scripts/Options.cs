using UnityEngine;
using System.Collections;

public class Options {

	public bool windowed;
	public bool invertY;
	public float masterVol;
	public float gameVol;
	public float musicVol;
	public float mouseSensitivity;
	public int resolutionIndex;

	//Initializes options by loading from PlayerPref, or setting to default values if a key doesn't exist already in PlayerPref
	public void InitializePrefs()
	{
		if(PlayerPrefs.HasKey("Windowed"))
		{
			if(PlayerPrefs.GetInt("Windowed") == 0)
			{
				windowed = false;
			}
			else
				windowed = true;
		}
		else
			windowed = false;
		

		if(PlayerPrefs.HasKey("InvertYAxis"))
		{
			if(PlayerPrefs.GetInt("InvertYAxis") == 0)
			{
				invertY = false;
			}
			else
				invertY = true;
		}
		else
			invertY = false;

		if(PlayerPrefs.HasKey("MasterVolume"))
		{
			masterVol = PlayerPrefs.GetFloat("MasterVolume");
		}
		else
			masterVol = 1.0F;

		if(PlayerPrefs.HasKey("GameVolume"))
		{
			gameVol = PlayerPrefs.GetFloat("GameVolume");
		}
		else
			gameVol = 1.0F;

		if(PlayerPrefs.HasKey("MusicVolume"))
		{
			musicVol = PlayerPrefs.GetFloat("MusicVolume");
		}
		else
			musicVol = 1.0F;

		if(PlayerPrefs.HasKey("MouseSensitivity"))
		{
			mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity");
		}
		else
			mouseSensitivity = 1.0F;

		if(PlayerPrefs.HasKey("Resolution"))
		{
			resolutionIndex = PlayerPrefs.GetInt("Resolution");
		}
		else
			resolutionIndex = 0;
	}

	//Sets and saves PlayerPref settings
	public void SavePrefs()
	{
		if(windowed)
			PlayerPrefs.SetInt("Windowed", 1);
		else
			PlayerPrefs.SetInt("Windowed", 0);

		if(invertY)
			PlayerPrefs.SetInt("InvertYAxis", 1);
		else
			PlayerPrefs.SetInt("InvertYAxis", 0);

		PlayerPrefs.SetFloat("MasterVolume", masterVol); 
		PlayerPrefs.SetFloat("GameVolume", gameVol);
		PlayerPrefs.SetFloat("MusicVolume", musicVol);
		PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
		PlayerPrefs.SetInt("Resolution", resolutionIndex);
		PlayerPrefs.Save();
	}
}