using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeedleFire : MonoBehaviour {

	#region Script's Summary
	//this script is controlling the movement of the Needle
	#endregion


	#region Variable Declaration
	//--------------------Variable Declaration-----------------------------

	[Tooltip("Drag the Needle Pin")]
	public GameObject needle_Pin_Object;

	private GameManager game_script;

	[SerializeField] private float fire_Speed;

	private PinBehaviour pin_Script;

	private Rigidbody2D needle_body;

	private MusicManager music_Manager_Script;
	private AudioSource shot_Sound;

	private bool can_Fire_Pin;
	private bool touched_The_Circle;


	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake (){

		needle_body = GetComponent<Rigidbody2D> ();
		needle_body.bodyType = RigidbodyType2D.Kinematic;
	}

	void Start () {

		//--------- variable definitions -------------
        
		touched_The_Circle = false;

        if (!needle_Pin_Object)
            pin_Script = FindObjectOfType<PinBehaviour>();
        else
            pin_Script = needle_Pin_Object.GetComponent<PinBehaviour>();

        game_script = FindObjectOfType<GameManager>();

        music_Manager_Script = FindObjectOfType<MusicManager>();

        if (music_Manager_Script)
            shot_Sound = music_Manager_Script.GetComponent<AudioSource>();

        //-------------------------------------------
    }

	void Update () {

		if (can_Fire_Pin) {
			needle_body.velocity = new Vector2 (0, fire_Speed);
		}
	}


	void OnTriggerEnter2D(Collider2D target){
        
		if (touched_The_Circle)
			return;

		if (target.tag == "Circle") {
			can_Fire_Pin = false;
			touched_The_Circle = true;
			needle_body.bodyType = RigidbodyType2D.Kinematic;
			needle_body.velocity = Vector2.zero;

			//set needle the child of the cirle
			needle_body.gameObject.transform.SetParent(target.transform);

			if(GameManager.current_Needle != null)
				game_script.CreateNeedle ();

			target.gameObject.GetComponent<ScoreManager> ().SetScore ();
		}
	}

	//----------------------------------------------------------------------
	#endregion

	#region User's Functions
	//----------------------User's Functions--------------------------------

	/// <summary>
	/// Trigger the mechanism for firing the pin.
	/// </summary>
	public void FireTheNeedle(){

        if (can_Fire_Pin)
            return;
        
		can_Fire_Pin = true;
		pin_Script.EnableComponent ();
        
		shot_Sound.clip = music_Manager_Script.musicArray[1];
		shot_Sound.Play ();
		shot_Sound.loop = false;
	}

	//----------------------------------------------------------------------

	#endregion
}
