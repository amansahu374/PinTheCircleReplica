using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefsManager : MonoBehaviour {

	const string VOLUME_KEY = "volume";
	const string DIFFICULTY_KEY = "difficulty";
	const string LEVEL_KEY = "level_";

	public static void SetVolume(float volume){

		if (volume > 0f && volume < 1f) {
			PlayerPrefs.SetFloat (VOLUME_KEY, volume);
		} else {
			Debug.LogError ("volume out of range");
		}
	}

	public static float GetVolume(){

		return PlayerPrefs.GetFloat (VOLUME_KEY);
	}

	public static void SetDifficulty(int difficulty){

		if (difficulty > 0 && difficulty < 4) {
			PlayerPrefs.SetFloat (DIFFICULTY_KEY, difficulty);
		} else {
			Debug.LogError ("difficulty out of range");
		}
	}

	public static float Getdifficulty(){

		return PlayerPrefs.GetFloat (DIFFICULTY_KEY);
	}


}
