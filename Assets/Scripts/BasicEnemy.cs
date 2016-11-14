using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class BasicEnemy : MonoBehaviour {
	public List<Vector3> patrolPath = new List<Vector3>();
	public float fieldOfView = 110;
	public float speed;
	public bool activelyDampened;
	public Image alertImage;
	public Sprite searchSprite, alertSprite;
	public float searchTime, chaseTime;
	public int patrolIndex;
	public float distToSeePlayer;

	private Renderer rend;
	private float timeSearched, timeChased;
	[SerializeField]private Vector3 lastPlayerPos, searchDir, startPos, startRot;
	private PlayerVisibility playerVis; 
	private NavMeshAgent navAgent;
	[SerializeField]private EnemyBehaviour enemyBehaviour;
	private ParticleSystem visionVisualizer;

	public bool ActivelyDampened{
		get{
			return activelyDampened;
		}
		set
		{
			activelyDampened = value;
			if(value == true)
			{
				rend.material.color = Color.blue;
			}
			else
				rend.material.color = Color.red;
		}
	}

	public enum EnemyBehaviour{
		OnDuty,
		OnSearch,
		OnPursuit
	};

	void Start()
	{
		alertImage.enabled = false;
		rend = GetComponent<Renderer>();
		rend.material.color = Color.red;
		playerVis = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerVisibility>();
		patrolIndex = 1;
		searchDir = Vector3.zero;
		timeSearched = 0;
		timeChased = 0;
		enemyBehaviour = EnemyBehaviour.OnDuty;
		startPos = transform.position;
		startRot = transform.rotation.eulerAngles;
		navAgent = GetComponent<NavMeshAgent>();
		visionVisualizer = GetComponentInChildren<ParticleSystem>();
		visionVisualizer.startLifetime = 0;
		visionVisualizer.Clear ();
	}

	void Update()
	{
		if(!activelyDampened)
			distToSeePlayer = playerVis.PlayerVis / 10;
		else
		{
			distToSeePlayer = playerVis.PlayerVis / 100;
		}
		visionVisualizer.startLifetime = distToSeePlayer/5;
		float playerDist = Vector3.Distance(playerVis.transform.position, transform.position);
		//Check for player
		if(playerDist < distToSeePlayer)
		{
			Vector3 targetDir = playerVis.transform.position - transform.position;
			float angle = Vector3.Angle(transform.forward, targetDir);
			if(angle < fieldOfView * .5f)
			{
				RaycastHit hitInfo;
				if(Physics.Raycast(transform.position, targetDir, out hitInfo))
				{
					if(hitInfo.transform.tag == "Player")
					{
						timeChased = 0;
						lastPlayerPos = playerVis.transform.position;
						enemyBehaviour = EnemyBehaviour.OnPursuit;
					}
				}
			}
		}

		if(enemyBehaviour == EnemyBehaviour.OnDuty)
			OnDuty();

		else if(enemyBehaviour == EnemyBehaviour.OnSearch)
			OnSearch();
		
		else if(enemyBehaviour == EnemyBehaviour.OnPursuit)
			OnPursuit();
	}

	private void OnCollisionEnter(Collision col)
	{
		Debug.Log("WeHit THE PLAYER");
		if (col.collider.tag == "Player")
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene("StartMenu");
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

	void OnDuty()
	{
		//Go to next Destination
		if(patrolPath.Capacity > 0)
		{
			navAgent.SetDestination(patrolPath[patrolIndex]);
			
			//If reached next Destination, start moving to the next destination. 
			if(transform.position.x == patrolPath[patrolIndex].x && transform.position.z == patrolPath[patrolIndex].z){
				patrolIndex++;
				//Keeps from going past array length. 
				if(patrolIndex != patrolPath.Capacity){
					navAgent.SetDestination(patrolPath[patrolIndex]);
				}
				
				//Resets to starting position of patrol.
				else if(patrolIndex >= patrolPath.Capacity){
					patrolIndex = 0;
					navAgent.SetDestination(patrolPath[patrolIndex]);
				}
			}
		}
		else
		{
			if(transform.position.x != startPos.x && transform.position.z != startPos.z)
			{
				navAgent.SetDestination(startPos);
			}
			else
			{
				if(transform.rotation != Quaternion.Euler(startRot))
				{
					transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(startRot), 60 * Time.deltaTime);
				}
			}
		}
	}

	void OnSearch()
	{
		alertImage.sprite = searchSprite;
		alertImage.enabled = true;
		if(timeSearched < searchTime)
		{
			timeSearched += Time.deltaTime;
			//pick random direction and move in that direction. Repeat once you you finish moving. 
			if(searchDir == Vector3.zero)
			{
				searchDir = (new Vector3(transform.position.x + Random.Range(-1,1), transform.position.y, transform.position.z +  Random.Range(-1,1)) - transform.position).normalized;
				Ray r = new Ray(transform.position, searchDir);
				RaycastHit hitInfo;
				if(Physics.Raycast(r, out hitInfo))
				{
					navAgent.SetDestination(hitInfo.point);
				}
			}
			else if(transform.position.x == navAgent.destination.x && transform.position.z == navAgent.destination.z)
			{
				searchDir = (new Vector3(transform.position.x + Random.Range(-1,1), transform.position.y, transform.position.z +  Random.Range(-1,1)) - transform.position).normalized;
				Ray r = new Ray(transform.position, searchDir);
				RaycastHit hitInfo;
				if(Physics.Raycast(r, out hitInfo))
				{
					navAgent.SetDestination(hitInfo.point - searchDir*2);
				}
			}
		}
		else
		{
			timeSearched = 0;
			searchDir = Vector3.zero;
			alertImage.enabled = false;
			enemyBehaviour = EnemyBehaviour.OnDuty;
		}
	}

	void OnPursuit()
	{
		alertImage.sprite = alertSprite;
		alertImage.enabled = true;
		if(timeChased < chaseTime)
		{
			timeChased += Time.deltaTime;
			navAgent.SetDestination(playerVis.transform.position);
			lastPlayerPos = playerVis.transform.position;
		}
		else
		{
			if(transform.position.x != lastPlayerPos.x && transform.position.z != lastPlayerPos.z)
			{
				navAgent.SetDestination(lastPlayerPos);
			}
			else
			{
				timeChased = 0;
				alertImage.enabled = false;
				enemyBehaviour = EnemyBehaviour.OnSearch;
			}
		}
	}

	public void Investigate(Vector3 point)
	{
		if(enemyBehaviour != EnemyBehaviour.OnPursuit)
		{
			enemyBehaviour = EnemyBehaviour.OnSearch;
			searchDir = (new Vector3(point.x, transform.position.y, point.z) - transform.position).normalized;
			
			navAgent.SetDestination(point - searchDir*2);
		}
	}

	public void Alert()
	{
		lastPlayerPos = playerVis.transform.position;
		enemyBehaviour = EnemyBehaviour.OnPursuit;
	}
}



//OLD PATROL CODE
//			{
//				if (transform.rotation.eulerAngles.y != waypointRot.eulerAngles.y)
//				{
//					if (Mathf.Abs (transform.rotation.eulerAngles.y - waypointRot.eulerAngles.y) < .0001)
//					{
//						transform.rotation = waypointRot;
//					}
//					else
//						transform.rotation = Quaternion.RotateTowards(transform.rotation, waypointRot, speed);
//				}
//				else if(transform.position != currentWaypoint)
//				{
//					transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
//				}
//				else
//				{
//					patrolIndex++;
//					//Keeps from going past array length. 
//					if(patrolIndex != patrolPath.Capacity){
//						currentWaypoint = patrolPath[patrolIndex];
//						Vector3 direction = currentWaypoint - transform.position;
//						waypointRot = Quaternion.LookRotation(direction, Vector3.up);
//						waypointRot.x = 0;
//						waypointRot.z = 0;
//					}
//
//					//Resets to starting position of patrol.
//					else if(patrolIndex >= patrolPath.Capacity){
//						patrolIndex = 0;
//						currentWaypoint = patrolPath[patrolIndex];
//						Vector3 direction = currentWaypoint - transform.position;
//						waypointRot = Quaternion.LookRotation(direction, Vector3.up);
//						waypointRot.x = 0;
//						waypointRot.z = 0;
//					}
//				}
//			}
//
//OLD LookAtCode
//bool LookAtPlayer()
//{
//	currentWaypoint = playerVis.transform.position;
//	Vector3 direction = currentWaypoint - transform.position;
//	waypointRot = Quaternion.LookRotation(direction, Vector3.up);
//	waypointRot.x = 0;
//	waypointRot.z = 0;
//	if (Mathf.Abs (transform.rotation.eulerAngles.y - waypointRot.eulerAngles.y) < 1)
//	{
//		transform.rotation = waypointRot;
//		return true;
//	}
//	else
//	{
//		transform.rotation = Quaternion.RotateTowards(transform.rotation, waypointRot, speed);
//		return false;
//	}
//}