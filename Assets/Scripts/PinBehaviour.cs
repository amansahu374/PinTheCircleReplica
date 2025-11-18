using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinBehaviour : MonoBehaviour {
	
	#region Script's Summary
	//This script is controling the visibility of the Needle Pin.
	#endregion


	#region Variable Declaration
	//--------------------Variable Declaration-----------------------------

	private SpriteRenderer needle_Pin_Render;

	private bool can_Fire_Pin;
	private bool touched_The_Circle;
    
	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake (){
		
		needle_Pin_Render = GetComponent<SpriteRenderer> ();
		needle_Pin_Render.enabled = false;
	}

	void Start () {

		//--------- variable definitions ---------


		//-------------------------------------------
	}

	void Update () {


	}

	//----------------------------------------------------------------------
	#endregion

	#region User's Functions
	//----------------------User's Functions--------------------------------

	/// <summary>
	/// Enables the SpriteRendered component.
	/// Called from NeedleFire
	/// </summary>
	public void EnableComponent(){

		needle_Pin_Render.enabled = true;
	}

	//----------------------------------------------------------------------

	#endregion
}
