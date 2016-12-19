using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cam : MonoBehaviour {

	private	Transform	Player;
	private	float		x, y;
	public	float		adjustmentX, adjustmentY;

	//EFEITO DA CAMERA COM LERP
	public	float		transition;
	public	bool		cameraEffect;

	//LIMITE DA CAMERA
	public	Transform	leftLimit, rightLimit;

	public	bool 		followY;
	private	float 		yCam;

	void Start () {
		Player = GameObject.Find ("Player").transform;		
	}

	void LateUpdate() {
		x = Player.position.x;
		y = Player.position.y;

		yCam = transform.position.y;

		if (followY) {
			yCam = y + adjustmentY;
		}

		if (x > leftLimit.position.x && x < rightLimit.position.x) {
			if (cameraEffect) {
				x = Player.position.x + adjustmentX;
				y = Player.position.y + adjustmentY;
				transform.position = Vector3.Lerp (transform.position, new Vector3 (x, yCam, transform.position.z), transition);

				adjustmentX = 0f;
				transition = 0.1f;
			} else {
				x = Player.position.x;
				y = Player.position.y;
				transform.position = new Vector3 (x + adjustmentX, y + yCam, transform.position.z);
			}
		} else {
			if (cameraEffect && transform.position.x > leftLimit.position.x && transform.position.x < rightLimit.position.x) {
				transform.position = Vector3.Lerp (transform.position, new Vector3 (x, yCam, transform.position.z), transition);
			}
		}
	}
}
