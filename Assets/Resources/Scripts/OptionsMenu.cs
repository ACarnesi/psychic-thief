using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour {

	private Options options = new Options();

	public Dropdown resDropdown;
	public Toggle windowedToggle;
	public Toggle invertYAxisToggle;
	public Slider sensitivitySlider;
	public Slider masterVolSlider;
	public Slider gameVolSlider;
	public Slider musicVolSlider;

	// Use this for initialization
	void Start () {
		NotificationCenter.Default.AddObserver("OpenOptionsMenu", OpenOptionsMenu);
		NotificationCenter.Default.AddObserver("OpenMainMenu", OpenMainMenu);
		options.InitializePrefs();
		ResetOptions();
		this.gameObject.SetActive(false);
	}


	#region Observer Methods
	public void OpenOptionsMenu(object o)
	{
		this.gameObject.SetActive(true);
	}

	public void OpenMainMenu(object o)
	{
		this.gameObject.SetActive(false);
	}
	#endregion

	#region OnValueChanged Button Methods
	//These update the options values in our options object
	public void UpdateResolutionIndex(int index)
	{
		options.resolutionIndex = index;
	}

	public void UpdateWindowed(bool toggled)
	{
		options.windowed = toggled;
	}
		
	public void UpdateMouseSensitivity(float sens)
	{
		options.mouseSensitivity = sens;
	}

	public void UpdateInvertYAxis(bool toggled)
	{
		options.invertY = toggled;
	}

	public void UpdateMasterVol(float vol)
	{
		options.masterVol = vol;
	}

	public void UpdateGameVol(float vol)
	{
		options.gameVol = vol;
	}

	public void UpdateMusicVol(float vol)
	{
		options.musicVol = vol;
	}
	#endregion

	public void MainMenuClick()
	{
		NotificationCenter.Default.PostNotification("OpenMainMenu");	
	}

	//Resets all values if cancel is clicked and returns player to main menu
	public void CancelOptionsClick()
	{
		options.InitializePrefs();
		ResetOptions();
		MainMenuClick();
	}

	//Saves all PlayerPrefs if confirm is clicked and returns player to main menu
	public void ConfirmOptionsClick()
	{
		options.SavePrefs();
		MainMenuClick();
	}

	//sets all UI values back to saved PlayerPref values
	public void ResetOptions()
	{
		resDropdown.value = options.resolutionIndex;
		windowedToggle.isOn = options.windowed;
		sensitivitySlider.value = options.mouseSensitivity;
		invertYAxisToggle.isOn = options.invertY;
		masterVolSlider.value = options.masterVol;
		gameVolSlider.value = options.gameVol;
		musicVolSlider.value = options.musicVol;
	}
}
