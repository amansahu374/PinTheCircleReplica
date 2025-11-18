using UnityEngine;
using UnityEngine.SceneManagement;

public class levelChanger : MonoBehaviour {
    
	void Start(){

		if (SceneManager.GetActiveScene ().buildIndex == 0) {
			Invoke ("AutoLoader", 3f);
		}
	}

	public void Loader(string name){
		Time.timeScale = 1f;
		SceneManager.LoadScene (name);
	}

	private void AutoLoader(){
		SceneManager.LoadScene (1);
	}
}
