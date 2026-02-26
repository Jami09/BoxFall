using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameHandler : MonoBehaviour
{
    //UI
    public static int score, coins; //C
    public static int highscore;
    int life;
    public GameObject[] lifeHearts, emptyHearts;
    public Text scoreText, bonusText, highScoreText, coinsText; //lifeText  //C
    public GameObject bonusTextObj; //lifeChange,
    public GameObject[] scoreChange; //det tal der popper op ved siden af trekanten når man får point, +10, +20, +30
    //camera color
    public Camera cam;
    public Color lifeColor, normCol;
    //boxes
    public GameObject[] basicBox;
    public GameObject[] xBox;
    public GameObject[] bonusBox, collectCoins; //C
    int selectSideBasic, selectSideCoins; //C
    int selectSideX;
    
    //x2
    public bool doubleScoreActive = false;
    public bool trippleScoreActive = false;
    int selectSide;

    //gameover
    public GameObject gameOverPanel;
    public bool playing, activateX;
   
    //basic
    float randomNumBasic, randomNumX, randomNumX2, randomNumCoins; //C

    //rigidbodies
    Rigidbody2D bbl, bbr, bbm, xbl, xbr, xbm, dbl, dbr, dbm, tbl, tbr, tbm, cl, cr, cm; //C

    void Awake()
    {
        //coins = 0;
        score = 0;
        life = 3;
        gameOverPanel.SetActive(false);        
        doubleScoreActive = false;
        trippleScoreActive = false;
        activateX = false;
        for (int i = 0; i < scoreChange.Length; i++)
        {
            scoreChange[i].SetActive(false);
        }        
        //lifeChange.SetActive(false);
        bonusTextObj.SetActive(false);

        for (int L = 0; L < lifeHearts.Length; L++)
        {
            lifeHearts[L].SetActive(true);
            emptyHearts[L].SetActive(true);
        }
    }

    void Start()
    {
        //get rigidbody for each box
        bbl = basicBox[0].GetComponent<Rigidbody2D>();
        bbr = basicBox[1].GetComponent<Rigidbody2D>();
        bbm = basicBox[2].GetComponent<Rigidbody2D>();
        xbl = xBox[0].GetComponent<Rigidbody2D>();
        xbr = xBox[1].GetComponent<Rigidbody2D>();
        xbm = xBox[2].GetComponent<Rigidbody2D>();
        dbl = bonusBox[0].GetComponent<Rigidbody2D>();
        dbr = bonusBox[1].GetComponent<Rigidbody2D>();
        dbm = bonusBox[2].GetComponent<Rigidbody2D>();
        tbl = bonusBox[3].GetComponent<Rigidbody2D>();
        tbr = bonusBox[4].GetComponent<Rigidbody2D>();
        tbm = bonusBox[5].GetComponent<Rigidbody2D>();
        cl = collectCoins[0].GetComponent<Rigidbody2D>();
        cr = collectCoins[1].GetComponent<Rigidbody2D>();
        cm = collectCoins[2].GetComponent<Rigidbody2D>();

        cam = cam.GetComponent<Camera>();

        //activateX after 5 seconds
        Invoke("activateXbox", 5f);

        //save high score
        highscore = PlayerPrefs.GetInt("highscore", highscore);
        //save coins
        coins = PlayerPrefs.GetInt("coins", coins);
    }

    // Update is called once per frame
    void Update()
    {        
        //update UI text
        scoreText.text = "" + score.ToString();
        coinsText.text = "" + coins.ToString();
        //lifeText.text = "Life: " + life.ToString();
                
        if(life <= 0)
        {
            dead();
        }

        switch (life)
        {
            case 0:
                lifeHearts[0].SetActive(false);
                lifeHearts[1].SetActive(false);
                lifeHearts[2].SetActive(false);
                break;
            case 1:
                lifeHearts[0].SetActive(true);
                lifeHearts[1].SetActive(false);
                lifeHearts[2].SetActive(false);
                break;
            case 2:
                lifeHearts[0].SetActive(true);
                lifeHearts[1].SetActive(true);
                lifeHearts[2].SetActive(false);
                break;
            case 3:
                lifeHearts[0].SetActive(true);
                lifeHearts[1].SetActive(true);
                lifeHearts[2].SetActive(true);
                break;
            default:
                Debug.Log("life heart error");
                break;
        }

        //double spawn
        randomNumX2 = Random.Range(20f, 30f);

        //spawn
        if (playing == true)
        {
            //spawn basic 
            Invoke("SpawnBasic", randomNumBasic);

            //spawn x
            Invoke("SpawnX", randomNumX);

            //spawn x2
            Invoke("doubleBox", randomNumX2);

            //spawn coins
            Invoke("SpawnCoins", randomNumCoins);
        }
    }

    public void addCoins()
    {
        if (playing == true)
        {
            coins = coins + 1;
            Debug.Log(coins);
        }
    }

    public void increaseScore()
    {
        if (playing == true)
        {
            if (doubleScoreActive == false && trippleScoreActive == false)
            {
                //+10
                score = score + 10;
                scoreChange[0].SetActive(true);
                Invoke("updateScoreText", 0.3f);
            }
            else if (doubleScoreActive == true)
            {
                //+20
                score = score + 20;
                scoreChange[1].SetActive(true);
                bonusText.text = "x2";
                bonusTextObj.SetActive(true);
                Invoke("updateScoreText", 0.3f);
            }
            else if (trippleScoreActive == true)
            {
                //+30
                score = score + 30;
                scoreChange[2].SetActive(true);
                bonusText.text = "x3";
                bonusTextObj.SetActive(true);
                Invoke("updateScoreText", 0.3f);
            }
        }
    }

    public void updateScoreText()
    {
        for (int i = 0; i < scoreChange.Length; i++)
        {
            scoreChange[i].SetActive(false);
        }
        CancelInvoke("updateScoreText");
    }
    public void updateLifeText()
    {
        //lifeChange.SetActive(false);
        CancelInvoke("updateLifeText");
    }

    public void doubleScore()
    {
        doubleScoreActive = true;
        Invoke("endBonus", 10f);
    }
    public void endBonus()
    {
        doubleScoreActive = false;
        trippleScoreActive = false;
        bonusTextObj.SetActive(false);
    }
    public void trippleScore()
    {
        trippleScoreActive = true;
        Invoke("endBonus", 10f);
    }

    public void returnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); //Reloads current scene
    }
        
    void SpawnBasic()
    {
        selectSideBasic = Random.Range(0, (basicBox.Length)); //random int, max is exclusive
        Instantiate(basicBox[selectSideBasic]);
       
        CancelInvoke("SpawnBasic");

        if (score <= 400)
        {
            randomNumBasic = Random.Range(0.6f, 0.8f);
            setDrag(1.2f);
        }
        else if (score > 400 && score <= 1000)
        {
            randomNumBasic = Random.Range(0.4f, 0.6f);
            setDrag(0.9f);
        }
        else if (score > 1000)
        {
            randomNumBasic = Random.Range(0.3f, 0.4f);
            setDrag(0.5f);
        }
    }

    void SpawnCoins()
    {
        if (activateX == true)
        {
            /* Vector3 position = transform.position;
             position[1] = 5.5f; // the y value
             transform.position = position;*/

            selectSideCoins = Random.Range(0, (collectCoins.Length));

            //change y so 3 coins can be spawned simultaneously
            float x, y, z;
            z = 0f;
            y = 5.5f;
            x = 0f;
            if (selectSideCoins == 0)
            {
                x = -1.5f;
            }
            else if (selectSideCoins == 1)
            {
                x = 0f;
            }
            else if (selectSideCoins == 2)
            {
                x = 1.5f;
            }

            for (int i = 0; i < 3; i++)
            {
                Instantiate(collectCoins[selectSideCoins], new Vector3(x, y+i, z), Quaternion.identity);
            }
            CancelInvoke("SpawnCoins");

            if (score <= 600)
            {
                randomNumCoins = Random.Range(6f, 8f);
            }
            else if (score > 600 && score <= 1500)
            {
                randomNumCoins = Random.Range(4f, 6f);
            }
            else if (score > 1500)
            {
                randomNumCoins = Random.Range(2.5f, 4f);
            }
        }        
    }

    void setDrag(float currentDrag)
    {
        bbl.drag = currentDrag;
        bbr.drag = currentDrag;
        bbm.drag = currentDrag;
        xbr.drag = currentDrag;
        xbl.drag = currentDrag;
        xbm.drag = currentDrag;
        dbl.drag = currentDrag;
        dbr.drag = currentDrag;
        dbm.drag = currentDrag;
        tbl.drag = currentDrag;
        tbm.drag = currentDrag;
        tbr.drag = currentDrag;
        cl.drag = currentDrag;
        cr.drag = currentDrag;
        cm.drag = currentDrag;
    }

    void SpawnX()
    {
        //start når activateX = true
        if (activateX == true)
        {
            selectSideX = Random.Range(0, (xBox.Length)); //random int, max is exclusive
            Instantiate(xBox[selectSideX]);

            CancelInvoke("SpawnX");

            if (score <= 400)
            {
                randomNumX = Random.Range(4f, 6f);
            }
            else if (score > 400 && score <= 1200)
            {
                randomNumX = Random.Range(2.5f, 4f);
            }
            else if (score > 1200)
            {
                randomNumX = Random.Range(1f, 2.5f);
            }
        }
    }
        
    void doubleBox()
    {
        selectSide = Random.Range(0, (bonusBox.Length));
        Instantiate(bonusBox[selectSide]);

        CancelInvoke("doubleBox");
    }

    public void loseLife()
    {
        if (playing == true)
        {
            life--;

            if (life >= 2)
            {
                cam.backgroundColor = lifeColor;
                Invoke("loseLifeColor", 0.2f);
            }
            else if (life == 1)
            {
                cam.backgroundColor = lifeColor;
            }

            //lifeChange.SetActive(true);
            Invoke("updateLifeText", 0.5f);

            //sfx
            GameObject PS = GameObject.Find("Player");
            PlayerScript playerScript = PS.GetComponent<PlayerScript>();
            playerScript.loseLifeSFX();

            //end bonus when losing a life
            endBonus();
        }
    }
    void loseLifeColor()
    {
        //return to normal color
        cam.backgroundColor = normCol;
        CancelInvoke("loseLifeColor");
    }

    void dead()
    {
        gameOverPanel.SetActive(true);
        playing = false;
        for (int i = 0; i < basicBox.Length; i++)
        {
            //Detroy(basicBox[i].gameObject);
            basicBox[i].SetActive(false);
        }
        for (int i = 0; i < bonusBox.Length; i++)
        {
            //Detroy(bonusBox[i].gameObject);
            bonusBox[i].SetActive(false);
        }
        for (int i = 0; i < xBox.Length; i++)
        {
            //Detroy(xBox[i].gameObject);
            xBox[i].SetActive(false);
        }

        //save high score, show score when dead - show text "new highscore" if score is higher than current highsscore
        if (score < highscore)
        {
            highScoreText.text = "" + score.ToString();
        }
        else if (score > highscore)
        {
            highscore = score;
            PlayerPrefs.SetInt("highscore", highscore);        
            highScoreText.text = "New highscore! " + highscore.ToString();
        }
    }

    public void beginGame()
    {
        playing = true;
        for (int i = 0; i < basicBox.Length; i++)
        {
            //Detroy(basicBox[i].gameObject);
            basicBox[i].SetActive(true);
        }
        for (int i = 0; i < bonusBox.Length; i++)
        {
            //Detroy(bonusBox[i].gameObject);
            bonusBox[i].SetActive(true);
        }
        for (int i = 0; i < xBox.Length; i++)
        {
            //Detroy(xBox[i].gameObject);
            xBox[i].SetActive(true);
        }
        for(int i = 0; i < collectCoins.Length; i++)
        {
            collectCoins[i].SetActive(true);
        }
    }

    void activateXbox()
    {
        activateX = true;
    }
}
