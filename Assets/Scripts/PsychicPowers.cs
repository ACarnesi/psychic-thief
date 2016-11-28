using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PsychicPowers : MonoBehaviour {
	int hallucinateLevel, passivePercepLevel, activePercepLevel;
	[SerializeField]BasicEnemy hallucinateTarget, activePercepTarget;
	[SerializeField]LayerMask enemyMask;
	Vector3 screenCenter;
	Camera cam;
	[SerializeField]List<Renderer> FoVList = new List<Renderer>();
	[SerializeField]bool visionSight;
	[SerializeField] private LayerMask playerLayer;
	private Animator attackAnim;
	private int selectedPower;

	void Start()
	{
		attackAnim = GetComponentInChildren<Animator>();
		cam = GetComponentInChildren<Camera>();
		visionSight = false;
		foreach(GameObject r in GameObject.FindGameObjectsWithTag ("FoV"))
		{
			Renderer rend = r.GetComponent<Renderer>();
			FoVList.Add(rend);
			rend.enabled = false;
		}
	}

	void Update()
	{
		if(Input.GetMouseButtonDown(0))
		{
			attackAnim.SetTrigger("ReadyAttack");
			attackAnim.SetFloat("EngageAttack", 0);
			attackAnim.SetFloat("CancelAttack", 0f);
		

//			Ray r = new Ray(cam.transform.position, cam.transform.forward);
//			RaycastHit hitInfo;
//			if(Physics.Raycast(r, out hitInfo))
//			{
//				if(hitInfo.collider.tag == "Enemy")
//				{
//					if(activePercepTarget == null)
//					{
//						activePercepTarget = hitInfo.transform.GetComponent<BasicEnemy>();
//						activePercepTarget.ActivelyDampened = true;
//					}
//					else
//					{
//						activePercepTarget.ActivelyDampened = false;
//						activePercepTarget = hitInfo.transform.GetComponent<BasicEnemy>();
//						activePercepTarget.ActivelyDampened = true;
//					}
//				}
//				else
//				{
//					if(activePercepTarget != null)
//					{
//						activePercepTarget.ActivelyDampened = false;
//						activePercepTarget = null;
//					}
//				}
//			}
		}

		else if(Input.GetMouseButtonDown(1))
		{
			attackAnim.SetFloat("CancelAttack", 1f);
		}

		else if(Input.GetMouseButtonUp(0))
		{
			attackAnim.SetFloat("EngageAttack", 1f);
		}

		if(Input.GetMouseButtonDown(1) && !Input.GetMouseButton(0))
		{
			Ray r = new Ray(cam.transform.position, cam.transform.forward);
			RaycastHit hitInfo;
			if(Physics.Raycast(r, out hitInfo))
			{
				Collider[] cols = Physics.OverlapSphere(hitInfo.point, 10, enemyMask);
				foreach(Collider c in cols)
				{
					BasicEnemy enemy = c.GetComponent<BasicEnemy>();
					enemy.Investigate(hitInfo.point);
				}
			}
		}

		if(Input.GetKeyDown(KeyCode.Q))
		{
			visionSight = !visionSight;
			foreach(Renderer r in FoVList)
			{
				if (visionSight)
				{
					r.enabled = true;
				}
				else
				{
					r.enabled = false;
				}
			}
		}
	}
}
