using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NeedleHead : MonoBehaviour {

	#region Script's Summary
	//This script is detecting the collision of pin from the head.
	#endregion


	#region Variable Declaration
	//--------------------Variable Declaration-----------------------------



	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake (){

	}

	void Start () {

		//--------- variable definitions ---------



		//-------------------------------------------
	}

	void Update () {

	}

	void OnTriggerEnter2D(Collider2D target){
		
		if (target.tag == "Needle") {
			Time.timeScale = 0f;
			SceneManager.LoadScene ("lose_screen");
			//transform.parent.GetComponent<Rigidbody2D> ().velocity = Vector2.zero;
		}
	}

	//----------------------------------------------------------------------
	#endregion

	#region User's Functions
	//----------------------User's Functions--------------------------------



	//----------------------------------------------------------------------

	#endregion
}
