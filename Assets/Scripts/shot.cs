using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shot : MonoBehaviour {

	private	float	tempTime;
	private float	lifeShot = 6;

	// Use this for initialization
	void Start () {
		tempTime = 0;
	}
	
	// Update is called once per frame
	void Update () {
		tempTime += Time.deltaTime;
		if (tempTime >= lifeShot) {
			Destroy (this.gameObject);
		}
	}

	void OnCollisionEnter2D(Collision2D col) {
		Destroy (this.gameObject);
	}
}
