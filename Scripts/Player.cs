using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour {

	private Rigidbody2D playerRB;
	public	float		speed;
	private	float		movimentoX;

	void Start () {
		playerRB = GetComponent<Rigidbody2D> ();
	}
	
	void Update () {
		movimentoX = Input.GetAxis ("Horizontal");
		playerRB.velocity = new Vector2 (movimentoX * speed, playerRB.velocity.y);
	}
}
