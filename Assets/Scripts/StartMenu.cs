using UnityEngine;
using System.Collections;

public class StartMenu : MonoBehaviour {

	// Use this for initialization
	void Start () {
		NotificationCenter.Default.AddObserver("OpenStartMenu", OpenStartMenu);
		NotificationCenter.Default.AddObserver("OpenMainMenu", OpenMainMenu);
		this.gameObject.SetActive(false);
	}

	#region Observer Methods
	public void OpenStartMenu(object o)
	{
		this.gameObject.SetActive(true);
	}

	public void OpenMainMenu(object o)
	{
		this.gameObject.SetActive(false);
	}
	#endregion

	//Calls all methods in the Key for "OpenMainMenu" in our Notification Center
	public void MainMenuClick()
	{
		NotificationCenter.Default.PostNotification("OpenMainMenu");	
	}
}
