using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour {

	#region Script's Summary
	//This script is creating new pins and calling the FireTheNeedle function on the newly created pins.
	#endregion


	#region Variable Declaration
	//--------------------Variable Declaration-----------------------------

	[SerializeField] private GameObject needle_prefab;

	public static GameObject current_Needle;

	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake (){

		CreateNeedle ();
	}

	void Start () {

		//--------- variable definitions -------------

		//-------------------------------------------
	}

	void Update () {

	}

	//----------------------------------------------------------------------
	#endregion

	#region User's Functions
	//----------------------User's Functions--------------------------------
	
	/// <summary>
	/// Call the NeedleFire script of current needle and call its FireTheNeedle function.
	/// Shoot the needle.
	/// </summary>
	public void ShootNeedle(){

		current_Needle.GetComponent<NeedleFire> ().FireTheNeedle();
	}

	/// <summary>
	/// Create a new needle and set it as current needle.
	/// </summary>
	public void CreateNeedle(){
		
		current_Needle = Instantiate (needle_prefab, transform.position, Quaternion.identity) as GameObject;
	}

	//----------------------------------------------------------------------

	#endregion
}
