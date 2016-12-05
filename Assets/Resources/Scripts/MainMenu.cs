using UnityEngine;
using System.Collections;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour {

	void Start()
	{
		NotificationCenter.Default.AddObserver("OpenMainMenu", OpenMainMenu);
		NotificationCenter.Default.AddObserver("OpenStartMenu", OpenStartMenu);
		NotificationCenter.Default.AddObserver("OpenOptionsMenu", OpenStartMenu);
		NotificationCenter.Default.AddObserver("OpenCreditsMenu", OpenStartMenu);
		this.gameObject.SetActive(false);
	}

	//These call corresponding methods in respective Keys to what button was clicked.
	public void StartMenuClick()
	{
		NotificationCenter.Default.PostNotification("OpenStartMenu");	
	}

	public void OptionsMenuClick()
	{
		NotificationCenter.Default.PostNotification("OpenOptionsMenu");	
	}

	public void CreditsMenuClick()
	{
		NotificationCenter.Default.PostNotification("OpenCreditsMenu");	
	}

	public void ExitClick()
	{
		#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
		#else
		Application.Quit();
		#endif
	}

	#region Observer Methods
	public void OpenMainMenu(object o)
	{
		this.gameObject.SetActive(true);
	}

	public void OpenStartMenu(object o)
	{
		this.gameObject.SetActive(false);
	}

	public void OpenOptionsMenu(object o)
	{
		this.gameObject.SetActive(false);
	}

	public void OpenCreditsMenu(object o)
	{
		this.gameObject.SetActive(false);
	}
	#endregion
}

