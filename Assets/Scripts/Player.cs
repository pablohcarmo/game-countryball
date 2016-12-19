using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour {

	private	soundController	soundController;

	[Header("Settings")]
	private	Animator		playerAnime;
	private Rigidbody2D	 	playerRB;
	public	float			speed, forceJump;
	private	float			movimentoX;

	public	LayerMask		whatIsGround;
	public	bool 			facingRight, jump, grounded;
	public	Transform		groundCheck;

	[Header("SHOOT")]
	public	bool			WithAGun, Shooting;
	public  Transform 		GunSpawn;
	public	GameObject		shotPrefab;
	public	float			shotPower;

	void Start () {
		soundController = FindObjectOfType (typeof(soundController)) as soundController;
		playerRB = GetComponent<Rigidbody2D> ();
		playerAnime = GetComponent<Animator> ();
	}
	
	void Update () {
		grounded = Physics2D.OverlapCircle (groundCheck.position, 0.2f, whatIsGround);
		playerRB.velocity = new Vector2 (movimentoX * speed, playerRB.velocity.y);

		//INPUTS
		movimentoX = Input.GetAxis ("Horizontal");
		playerAnime.SetBool ("grounded", grounded);
		playerAnime.SetBool ("shot", Shooting);
		playerAnime.SetBool ("gun", WithAGun);


		//FLIP
		if (movimentoX > 0 && !facingRight) {
			Flip ();
		}

		if (movimentoX < 0 && facingRight) {
			Flip ();
		}

		if (movimentoX != 0 && grounded) {
			playerAnime.SetBool ("walk", true);
		} else {
			playerAnime.SetBool ("walk", false);
		}

		//JUMP
		if (Input.GetButtonDown ("Jump") && grounded) {
			playerRB.AddForce (new Vector2 (0, forceJump));
		}

		//SHOTING
		if (Input.GetKeyDown(KeyCode.Z) && !WithAGun) {
			WithAGun = true;
			playerAnime.SetBool ("gun", true);
		} else if (Input.GetKeyDown(KeyCode.Z) && WithAGun) {
			Shooting = false;
			WithAGun = false;
			playerAnime.SetBool ("gun", false);
		}

		if (Input.GetKey(KeyCode.X) && WithAGun && !Shooting && grounded) {
			StartCoroutine ("Shoot");


		}
	}

	void Flip(){
		facingRight = !facingRight;
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		shotPower *= -1;
		transform.localScale = theScale;
	}

	IEnumerator Shoot() {
		WithAGun = false;
		Shooting = true;
		playerAnime.SetBool ("shot", true);
		yield return new WaitForSeconds (0.2f);
		GameObject tempPrefab = Instantiate (shotPrefab) as GameObject;
		tempPrefab.transform.position = GunSpawn.position;
		tempPrefab.GetComponent<Rigidbody2D> ().AddForce (new Vector2 (shotPower, 0));
		soundController.playSound (soundFX.G36K);
		yield return new WaitForSeconds (0.03f);
		WithAGun = true;
		Shooting = false;
	}

}