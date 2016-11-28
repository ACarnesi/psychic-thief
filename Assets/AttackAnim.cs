using UnityEngine;
using System.Collections;

public class AttackAnim : MonoBehaviour {

	GameObject blackJack;

	void Start()
	{
		blackJack = GameObject.FindGameObjectWithTag("BlackJack");
	}

	public void CheckForHit()
	{
		RaycastHit hitInfo;
		if(Physics.SphereCast(blackJack.transform.position, .5f, blackJack.transform.forward, out hitInfo, .5f))
		{
			Debug.Log(hitInfo.collider.gameObject);
			if(hitInfo.collider.tag == "Enemy")
			{
				BasicEnemy bS = hitInfo.collider.GetComponent<BasicEnemy>();
				bS.Attacked();
			}
			else
			{
				//Make Sound if hit other object
			}
		}
	}
}
