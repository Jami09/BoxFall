using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deathLineScript : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Basic")
        {
            //-1 life when box hits death line
            GameObject GH = GameObject.Find("GameHandler");
            GameHandler gameHandler = GH.GetComponent<GameHandler>();
            gameHandler.loseLife();
            Destroy(collision.gameObject);
        }
        //deastroy xBox
        if (collision.gameObject.tag == "X")
        {
            Destroy(collision.gameObject);
        }

    }
}
