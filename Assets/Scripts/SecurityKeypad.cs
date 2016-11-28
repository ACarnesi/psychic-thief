using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SecurityKeypad : MonoBehaviour {

	Camera mainCamera, keypadCamera;
	DoorScript door;
	Text ioText;
	string idInput, lockID;
	bool inUse;
	int numInputs;

	// Use this for initialization
	void Start () {
		mainCamera = Camera.main;
		keypadCamera = GetComponentInChildren<Camera>();
		inUse = false;
	}
	
	// Update is called once per frame
	void Update () {
		if(inUse)
		{
			if(Input.GetKeyDown(KeyCode.Alpha1))
			{
				numInputs++;
				idInput = idInput + "1";
			}
		}
	}

	void EnterResponse()
	{
		if(idInput == lockID)
		{
			idInput = "Acess Granted";
		}
		else 
		{
			idInput = "Acess Denied";
		}
	}
}
