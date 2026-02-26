using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class xBox : MonoBehaviour
{
    static int score;

    void Update()
    {
        score = GameHandler.score;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("colX");
        if (collision.gameObject.tag == "Basic" || collision.gameObject.tag == "Coin")
        {            
            if (score < 10)
            {
                Destroy(this.gameObject);
            }
            if (score > 10)
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
