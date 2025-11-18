using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour {

	#region Script's Summary
	//This script is managing the scores
	#endregion


	#region Variable Declaration
	//--------------------Variable Declaration-----------------------------

	[SerializeField] private Text score_object;

	private int _currentScore;
    private int _highScore;

	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake (){
		_currentScore = 0;
	}

	void Start () {

        //--------- variable definitions ---------

        _highScore = PlayerPrefs.GetInt("HighScore", 0);

        //-------------------------------------------
    }

	void Update () {

	}

	//----------------------------------------------------------------------
	#endregion

	#region User's Functions
	//----------------------User's Functions--------------------------------

	public void SetScore(){

		_currentScore++;
		score_object.text = _currentScore.ToString ();
        SaveScore();
    }

    public void SaveScore()
    {
        if (_currentScore > _highScore)
        {
            PlayerPrefs.SetInt("HighScore", _currentScore);
        }
    }

	//----------------------------------------------------------------------

	#endregion
}
