using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doubleBoxScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        //destroy other boxes, so it has spawn priority
        if (collision.gameObject.tag == "Basic" || collision.gameObject.tag == "X" || collision.gameObject.tag == "Coin")
        {            
            Destroy(collision.gameObject);         
        }
    }
}
