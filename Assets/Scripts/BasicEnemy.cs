using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BasicEnemy : MonoBehaviour {
	public List<Vector3> patrolPath = new List<Vector3>();
	public float fieldOfView = 110;
	public float speed;
	public bool activelyDampened;
	public Sprite alertSprite, suspiciousSprite;


	public bool alert;
	public int patrolIndex;
	public float distToSeePlayer;
	private Vector3 lastPlayerPos;
	private Vector3 currentWaypoint;
	private Quaternion waypointRot;
	private PlayerVisibility playerVis; 

	void Start()
	{
		Alert = false;
		playerVis = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerVisibility>();
		patrolIndex = 1;
		currentWaypoint = patrolPath[patrolIndex];
		Vector3 direction = currentWaypoint - transform.position;
		waypointRot = Quaternion.LookRotation(direction, Vector3.up);
		waypointRot.x = 0;
		waypointRot.z = 0;
	}

	void Update()
	{
		distToSeePlayer = playerVis.PlayerVis / 50;
		float playerDist = Vector3.Distance(playerVis.transform.position, transform.position);
		if(!Alert)
		{
			if(playerDist < distToSeePlayer)
			{
				Vector3 targetDir = playerVis.transform.position - transform.position;
			float angle = Vector3.Angle(transform.forward, targetDir);
				Debug.Log (angle);
				if(angle < fieldOfView * .5f)
				{
					Alert = true;
				}
			}

			if (transform.rotation.eulerAngles.y != waypointRot.eulerAngles.y)
			{
				if (Mathf.Abs (transform.rotation.eulerAngles.y - waypointRot.eulerAngles.y) < .0001)
				{
					transform.rotation = waypointRot;
				}
				else
					transform.rotation = Quaternion.RotateTowards(transform.rotation, waypointRot, speed);
			}
			else if(transform.position != currentWaypoint)
			{
				transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
			}
			else
			{
				patrolIndex++;
				//Keeps from going past array length. 
				if(patrolIndex != patrolPath.Capacity){
					currentWaypoint = patrolPath[patrolIndex];
					Vector3 direction = currentWaypoint - transform.position;
					waypointRot = Quaternion.LookRotation(direction, Vector3.up);
					waypointRot.x = 0;
					waypointRot.z = 0;
				}

				//Resets to starting position of patrol.
				else if(patrolIndex >= patrolPath.Capacity){
					patrolIndex = 0;
					currentWaypoint = patrolPath[patrolIndex];
					Vector3 direction = currentWaypoint - transform.position;
					waypointRot = Quaternion.LookRotation(direction, Vector3.up);
					waypointRot.x = 0;
					waypointRot.z = 0;
				}
			}
		}
		else
		{
			Debug.Log("We are alert");
		}
	}

	void OnCollisionEnter(Collision col)
	{
		if (col.collider.tag == "Player")
		{
			Alert = true;
		}
	}

	public bool Alert
	{
		get{
			return alert;
		}
		private set{
			alert = value;
			if(value == true)
			{
				
			}
			else
			{
				
			}
		}
	}

	void OnDrawGizmos()
	{
		for(int i = 1; i < patrolPath.Capacity; i++)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(patrolPath[i - 1], patrolPath[i]);
		}
	}
}
