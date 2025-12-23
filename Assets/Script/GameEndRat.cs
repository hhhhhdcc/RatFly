using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEndRat : MonoBehaviour
{
    public GameObject endGameRat;
    public RatController ratController;
    public SpriteRenderer sr;   

    void Update()
    {
        if (ratController.isGameOver)
        {
            sr.enabled = true;
        }
    }
}
