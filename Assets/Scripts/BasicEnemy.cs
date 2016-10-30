using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BasicEnemy : MonoBehaviour {
	public List<Vector3> patrolPath = new List<Vector3>();
	public float fieldOfView = 110;
	public float speed;
	public bool activelyDampened;

	public bool alert;
	public int patrolIndex;
	private float distToSeePlayer;
	private Vector3 lastPlayerPos;
	private Vector3 currentWaypoint;
	private Quaternion waypointRot;
	private PlayerVisibility playerVis; 

	void Start()
	{
		alert = false;
		playerVis = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerVisibility>();
		patrolIndex = 1;
		currentWaypoint = patrolPath[patrolIndex];
		waypointRot = Quaternion.LookRotation(currentWaypoint);
		waypointRot.x = 0;
		waypointRot.z = 0;
	}

	void Update()
	{
		Debug.Log(waypointRot.eulerAngles);
		distToSeePlayer = playerVis.PlayerVis / 50;
		float playerDist = Vector3.Distance(playerVis.transform.position, transform.position);
		if(!alert)
		{
//			Debug.Log("Dist to see Player" + distToSeePlayer.ToString());
//			Debug.Log("Player Dist: " + playerDist.ToString());
			if(playerDist < distToSeePlayer)
			{
//				Debug.Log("player close enough");
				Vector3 targetDir = playerVis.transform.position - transform.position;
				float angle = Vector3.Angle(transform.position, targetDir);
				if(angle < fieldOfView * .5f)
				{
					alert = true;
//					Debug.Log("Player has been seen");
					//StartCoroutine("PursuePlayer");
				}
			}
//			else if(transform.position != currentWaypoint)
//			{
//				Debug.Log("We are moving");
//				transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
//			}
			if(transform.rotation == waypointRot && transform.position != currentWaypoint)
			{
				transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
			}
			else if(transform.rotation != waypointRot)
			{
				transform.rotation = Quaternion.RotateTowards(transform.rotation, waypointRot, speed);
			}
			else
			{
				patrolIndex++;
				//Keeps from going past array length. 
				if(patrolIndex != patrolPath.Capacity){
					currentWaypoint = patrolPath[patrolIndex];
					waypointRot = Quaternion.LookRotation(currentWaypoint);
					waypointRot.x = 0;
					waypointRot.z = 0;
				}

				//Resets to starting position of patrol.
				else if(patrolIndex >= patrolPath.Capacity){
					patrolIndex = 0;
					currentWaypoint = patrolPath[patrolIndex];
					waypointRot = Quaternion.LookRotation(currentWaypoint);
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

	void OnDrawGizmos()
	{
		for(int i = 1; i < patrolPath.Capacity; i++)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(patrolPath[i - 1], patrolPath[i]);
		}
	}
}
