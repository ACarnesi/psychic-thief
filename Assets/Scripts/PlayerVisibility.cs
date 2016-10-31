using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerVisibility : MonoBehaviour {

	public List<Light> lightList = new List<Light>();
	public MainMenu mainMenu;

	[SerializeField]private float playerVis;
	private Vector3 locationLastFrame;


	public float PlayerVis
	{
		get
		{
			return playerVis;
		}
	}

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {

		if(Input.GetKeyUp(KeyCode.Escape))
		{
			if(mainMenu.gameObject.activeSelf)
			{
				mainMenu.gameObject.SetActive(false);
				Time.timeScale = 1;
			}
			else
			{
				mainMenu.gameObject.SetActive(true);
				Time.timeScale = 0;
			}
		}

		playerVis = 0;
		float playerSpeed = Vector3.Distance (locationLastFrame, transform.position) / Time.deltaTime;
		locationLastFrame = transform.position;
		foreach(Light l in lightList)
		{
			Vector3 directionToBody, directionToHead;
			directionToBody = transform.position - l.transform.position;
			directionToHead = (new Vector3 (transform.position.x, transform.position.y + transform.localScale.y, transform.position.z) - l.transform.position);

			RaycastHit hitInfo;
			if(Physics.Raycast(l.transform.position, directionToBody, out hitInfo))
			{
				if(hitInfo.collider.tag == "Player")
				{
					float playerDistance = Vector3.Distance (transform.position, l.transform.position);
					playerVis += (l.range - playerDistance) * l.intensity;
				}

				else if(Physics.Raycast(l.transform.position, directionToHead, out hitInfo))
				{
					if(hitInfo.collider.tag == "Player")
					{
						float playerDistance = Vector3.Distance (transform.position, l.transform.position);
						playerVis += (l.range - playerDistance) * l.intensity;
					}
				}
			}
		}
		if (playerSpeed != 0)
			playerVis *= playerSpeed;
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
