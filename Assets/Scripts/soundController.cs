﻿using UnityEngine;
using System.Collections;

public enum soundFX{
	G36K,

}

public class soundController : MonoBehaviour {

	public  AudioClip G36K;
	private AudioSource audio;

	public static soundController instance;

	void Start () {
		audio = GetComponent<AudioSource> ();
		instance = this;
	}

	public static void playSound(soundFX currentSound) {
		switch (currentSound) {
		case soundFX.G36K:
			instance.audio.PlayOneShot (instance.G36K);
			break;
		}
	}
}
