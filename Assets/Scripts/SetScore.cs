using UnityEngine;
using UnityEngine.UI;

public class SetScore : MonoBehaviour {

    #region Script's Summary
    //This script is displaying high score
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-------------------------------


    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    void Awake()
    {

    }

    void Start()
    {

        //--------- variable definitions ---------

        SetHighScore();

        //-------------------------------------------
    }

    void Update()
    {

    }

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    void SetHighScore()
    {
        GetComponent<Text>().text = "High Score : " + PlayerPrefs.GetInt("HighScore", 0).ToString();
    }

    //----------------------------------------------------------------------

    #endregion
}
