using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerVisibility : MonoBehaviour {

	public List<Light> lightList = new List<Light>();
	public float playerVisibility;

	private Vector3 locationLastFrame;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		playerVisibility = 0;
		float playerSpeed = Vector3.Distance (locationLastFrame, transform.position) / Time.deltaTime;
		locationLastFrame = transform.position;
		Debug.Log (playerSpeed);
		foreach(Light l in lightList)
		{
			float playerDistance = Vector3.Distance (transform.position, l.transform.position);
			playerVisibility += (l.range - playerDistance) * l.intensity;
		}
		if (playerSpeed != 0)
			playerVisibility *= playerSpeed;
	}

	void OnTriggerEnter(Collider col)
	{
		if(col.tag == "Light")
		{
			lightList.Add (col.GetComponent<Light>());
		}
	}

	void OnTriggerExit(Collider col)
	{
		if(col.tag == "Light")
		{
			lightList.Remove (col.GetComponent<Light>());
		}
	}
}
