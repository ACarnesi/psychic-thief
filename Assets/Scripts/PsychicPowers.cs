using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PsychicPowers : MonoBehaviour {
	int hallucinateLevel, passivePercepLevel, activePercepLevel;
	[SerializeField]BasicEnemy hallucinateTarget, activePercepTarget;
	[SerializeField]LayerMask enemyMask;
	Vector3 screenCenter;
	Camera cam;
	[SerializeField]List<ParticleSystem> visionFieldList = new List<ParticleSystem>();
	[SerializeField]bool visionSight;

	void Start()
	{
		cam = GetComponentInChildren<Camera>();
		visionSight = false;
		foreach(GameObject g in GameObject.FindGameObjectsWithTag ("VisionParticles"))
		{
			visionFieldList.Add(g.GetComponent<ParticleSystem>());
		}
		foreach(ParticleSystem pS in visionFieldList)
		{
			pS.Stop ();
			pS.Clear ();
		}
	}

	void Update()
	{
		if(Input.GetMouseButtonDown(0))
		{
			Ray r = new Ray(cam.transform.position, cam.transform.forward);
			RaycastHit hitInfo;
			if(Physics.Raycast(r, out hitInfo))
			{
				if(hitInfo.collider.tag == "Enemy")
				{
					if(activePercepTarget == null)
					{
						activePercepTarget = hitInfo.transform.GetComponent<BasicEnemy>();
						activePercepTarget.ActivelyDampened = true;
					}
					else
					{
						activePercepTarget.ActivelyDampened = false;
						activePercepTarget = hitInfo.transform.GetComponent<BasicEnemy>();
						activePercepTarget.ActivelyDampened = true;
					}
				}
				else
				{
					if(activePercepTarget != null)
					{
						activePercepTarget.ActivelyDampened = false;
						activePercepTarget = null;
					}
				}
			}
		}

		else if(Input.GetMouseButtonDown(1))
		{
			Ray r = new Ray(cam.transform.position, cam.transform.forward);
			RaycastHit hitInfo;
			if(Physics.Raycast(r, out hitInfo))
			{
				Collider[] cols = Physics.OverlapSphere(hitInfo.point, 50, enemyMask);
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
			foreach(ParticleSystem pS in visionFieldList)
			{
				if (visionSight)
				{
					pS.Play ();
				}
				else
				{
					pS.Stop();
					pS.Clear ();
				}
			}
		}
	}
}
