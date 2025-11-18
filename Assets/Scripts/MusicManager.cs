using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour {

	public AudioClip[] musicArray;
	private bool isPlaying = false;
	private AudioSource playAudio;

	// Use this for initialization
	void Awake() {
		DontDestroyOnLoad (gameObject);
		playAudio = GetComponent<AudioSource>();
	}

	void Start(){
	}

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }

    private void OnEnable()
	{
		SceneManager.sceneLoaded += OnLevelFinishedLoading;
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= OnLevelFinishedLoading;
	}

	protected void OnLevelFinishedLoading(Scene scene, LoadSceneMode sceneMode)
	{
		//Debug.Log("Level " + scene.name + musicArray[0].name);
		if (scene.buildIndex == 1) {
			playAudio.clip = musicArray [0];
			playAudio.Play ();
			playAudio.loop = true;
			//audioSource.loop = true;
		}
	}

	public void changeVolume(float volume){

		playAudio.volume = volume;
		//Debug.Log (Scene.name);
		//Debug.Log(SceneManager.GetActiveScene ().buildIndex);

		//if (SceneManager.GetActiveScene ().buildIndex == 1) {

		//	Debug.Log (SceneManager.GetActiveScene().name);
		//}//
	}
}
