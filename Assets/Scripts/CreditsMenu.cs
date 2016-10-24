using UnityEngine;
using System.Collections;

public class CreditsMenu : MonoBehaviour {

	// Use this for initialization
	void Start () {
		NotificationCenter.Default.AddObserver("OpenCreditsMenu", OpenCreditsMenu);
		NotificationCenter.Default.AddObserver("OpenMainMenu", OpenMainMenu);
		this.gameObject.SetActive(false);
	}

	#region Observer Methods
	public void OpenCreditsMenu(object o)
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
