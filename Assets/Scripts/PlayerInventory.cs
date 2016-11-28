using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour {
	List<Item> itemList = new List<Item>();
	[SerializeField] private LayerMask playerLayer;
	Camera cam; 

	void Start()
	{
		cam = GetComponentInChildren<Camera>();
	}

	void Update()
	{
		Ray r = new Ray(cam.transform.position, cam.transform.forward*100);
		RaycastHit hitInfo;
		Physics.Raycast(cam.transform.position, cam.transform.forward, out hitInfo, 2, playerLayer);
		if(Input.GetKeyDown(KeyCode.E))
		{
			Debug.Log(hitInfo.collider.gameObject);
			if(hitInfo.collider.tag == "Item")
			{
				AddItem(hitInfo.collider.GetComponent<Item>());
			}
			else if(hitInfo.collider.tag == "DoorLock")
			{
				DoorLock dL = hitInfo.collider.GetComponent<DoorLock>();
				dL.Interact(SearchInventory(dL.LockID));
			}
			else if(hitInfo.collider.tag == "SecurityKeypad")
			{
				SecurityKeypad sK = hitInfo.collider.GetComponent<SecurityKeypad> ();
				sK.Interact ();
			}
		}
	}

	public void AddItem(Item i)
	{
		itemList.Add(i);
		i.transform.position = transform.position;
		Destroy(i.GetComponent<Renderer>());
		Destroy(i.GetComponent<Collider>());
		Debug.Log("Item Added");
	}

	public string SearchInventory(string ID)
	{
		foreach (Item i in itemList)
		{
			if(i.keyID == ID)
			{
				return i.keyID;
			}
			else
				continue;
		}
		return "";
	}
}
