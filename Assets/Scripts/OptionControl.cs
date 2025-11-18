using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionControl : MonoBehaviour {

	public Slider volumeSlider;
	public Slider difficultySlider;
	private MusicManager changeVolumeLevel;

	// Use this for initialization
	void Start () {
		
		volumeSlider = volumeSlider.GetComponent<Slider> ();
		difficultySlider = difficultySlider.GetComponent<Slider> ();

		changeVolumeLevel = FindObjectOfType<MusicManager> ();

		SetSlider ();
	}

	void Update(){
		changeVolumeLevel.changeVolume (volumeSlider.value);
	
	}
	void SetSlider(){
		
		volumeSlider.value = PrefsManager.GetVolume ();
		difficultySlider.value = PrefsManager.Getdifficulty ();

	}

	public void SaveAndExit(){

		PrefsManager.SetVolume (volumeSlider.value);
		PrefsManager.SetDifficulty ((int)(difficultySlider.value));

		//Debug.Log (PrefsManager.GetVolume ());
		//Debug.Log (PrefsManager.Getdifficulty ());
	}

	public void SetDefaultValues(){

		PrefsManager.SetVolume (0.5f);
		PrefsManager.SetDifficulty (1);

		SetSlider ();
	}
}
