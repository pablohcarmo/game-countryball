using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gun : MonoBehaviour {

	public  float			timeShot;
	private float			timeShoting;


	void Update () {
		timeShoting += Time.deltaTime;
		if (Input.GetButton ("Fire1") && timeShoting > timeShot) {
			timeShoting = 0;
		}
	}

}
