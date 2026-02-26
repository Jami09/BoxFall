using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private Vector3 screenPoint;
    private Vector3 offset;
    public GameObject playerInfo;
    public AudioSource loseLifeSound, bonusSound, basicSound;//, BackgroundSound;

    void Start()
    {
        loseLifeSound = loseLifeSound.GetComponent<AudioSource>();
        bonusSound = bonusSound.GetComponent<AudioSource>();
        basicSound = basicSound.GetComponent<AudioSource>();
        /*BackgroundSound = BackgroundSound.GetComponent<AudioSource>();

        BackgroundSound.Play();*/
    }

    public void loseLifeSFX()
    {
        loseLifeSound.Play();
    }
    //drag player
    void OnMouseDown()
    {
        offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z));

        GameObject GH = GameObject.Find("GameHandler");
        GameHandler gameHandler = GH.GetComponent<GameHandler>();
        gameHandler.beginGame();

        playerInfo.SetActive(false);
    }

    void OnMouseDrag()
    {      
        Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
        Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint) + offset;
        transform.position = curPosition;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("destroy box");

        GameObject GH = GameObject.Find("GameHandler");
        GameHandler gameHandler = GH.GetComponent<GameHandler>();
        //basic hit, increase score --- X hit, lose life
        if (collision.gameObject.tag == "Basic")
        {
            Debug.Log("bb");
            gameHandler.increaseScore();
            Destroy(collision.gameObject);
            basicSound.Play();
        }
        else if (collision.gameObject.tag == "X")
        {
            Debug.Log("bx");
            gameHandler.loseLife();
            Destroy(collision.gameObject);
            //loseLifeSound.Play();
        }
        else if (collision.gameObject.tag == "Double")
        {
            Debug.Log("x2");
            gameHandler.doubleScore();
            Destroy(collision.gameObject);
            bonusSound.Play();
        }
        else if (collision.gameObject.tag == "Tripple")
        {
            Debug.Log("x3");
            gameHandler.trippleScore();
            Destroy(collision.gameObject);
            bonusSound.Play();
        }
        else if(collision.gameObject.tag == "Coin")
        {
            Debug.Log("coin");
            gameHandler.addCoins();
            Destroy(collision.gameObject);
        }
    }
}
