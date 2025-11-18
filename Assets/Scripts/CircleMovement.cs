using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleMovement : MonoBehaviour {

	#region Script's Summary
	//This script is controlling the rotation of the circle(target).
	#endregion


	#region Variable Declaration
	//--------------------Variable Declaration-----------------------------

	private float circle_Rotation_Speed;

	private bool can_Circle_Rotate;
	private float circle_Rotation_Angle;

	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake (){

	}

	void Start () {

		//--------- variable definitions ---------

		circle_Rotation_Speed = 50f;
		can_Circle_Rotate = true;

		//-------------------------------------------

		StartCoroutine (RotationSpeed ());
	}

	void Update () {

		if (can_Circle_Rotate) {
			RotateCircle ();
		}
	}

	//----------------------------------------------------------------------
	#endregion

	#region User's Functions
	//----------------------User's Functions--------------------------------

	/// <summary>
	/// Changes the rotation speed of the circle.
	/// </summary>
	/// <returns>Call itself in a predefined no. of seconds</returns>
	IEnumerator RotationSpeed(){
		yield return new WaitForSeconds (2f);

		if (Random.Range (0, 2) > 0) {
			circle_Rotation_Speed = -Random.Range (50, 100);
		} else {
			circle_Rotation_Speed = Random.Range(50, 100);
		}
		StartCoroutine (RotationSpeed ());
	}

	/// <summary>
	/// Rotates the circle about Z axis.
	/// </summary>
	void RotateCircle(){

		circle_Rotation_Angle = transform.rotation.eulerAngles.z;
		circle_Rotation_Angle += circle_Rotation_Speed * Time.deltaTime;
		transform.rotation = Quaternion.Euler (new Vector3 (0, 0, circle_Rotation_Angle));
	}

	//----------------------------------------------------------------------

	#endregion
}
