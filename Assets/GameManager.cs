using System.Collections;

using System.Collections.Generic;

using UnityEngine;

using TMPro;



public class GameManager : MonoBehaviour

{

    public TMP_Text scoretxt;



    public int score = 0;



    private void Start()

    {

        scoretxt.text = "Score: " + score;

    }





    public void SphereCollected(int points)

    {

        score += points;

        scoretxt.text = "Score: " + score;

    }

}
