using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class fightingCamera : MonoBehaviour
{
    public GameObject[] Fighters;
    public GameObject[] SecretFighters;
    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public Transform fighter1;
    public Transform fighter2;
    public AudioSource Music;
    public GameObject roundOver;
    public GameObject finishHim;
    public GameObject finishHer;
    private bool girlDied;
    public int roundNum;
    private Text roundText;
    public AudioClip[] voiceClips;
    public AudioSource roundAudioSource;
    mkPlayer fighter1Script;
    mkPlayer fighter2Script;
    int gameMode;
    bool roundEnded;
    public bool lockCamera;
    public bool pitFatal;
    public bool playFatality;
    public int fatalType;
    public bool endRound;
    public AudioClip FatalJingle;
    public AudioClip FatalJingle2;
    private bool fatalStarted;
    // Start is called before the first frame update
    void Start()
    {
        finishHim =GameObject.Find("FinishHim");
        finishHer = GameObject.Find("FinishHer");
        finishHim.SetActive(false);
        finishHer.SetActive(false);
        gameMode = PlayerPrefs.GetInt("gameMode", 0);
        //playerpref get data
        for (int i = 0; i < Fighters.Length; i++)
        {
            if(Fighters[i].name == PlayerPrefs.GetString("Fighter1"))
            {
                fighter1 = Instantiate(Fighters[i], spawnPoint1.position, transform.rotation).transform;
                fighter1.name = PlayerPrefs.GetString("Fighter1");
            }
            if (Fighters[i].name == PlayerPrefs.GetString("Fighter2"))
            {
                fighter2 = Instantiate(Fighters[i], spawnPoint2.position, transform.rotation).transform;
                fighter2.name = PlayerPrefs.GetString("Fighter2");
                fighter2.localScale = new Vector3(-1, 1,1);//flips him
            }
        }
        //playing as secret chars
        if (PlayerPrefs.GetString("Fighter1").StartsWith("Secret"))
        {
            for (int i = 0; i < SecretFighters.Length; i++)
            {
                if ("Secret"+ SecretFighters[i].name == PlayerPrefs.GetString("Fighter1"))
                {
                    fighter1 = Instantiate(SecretFighters[i], spawnPoint1.position, transform.rotation).transform;
                    fighter1.name = SecretFighters[i].name;
                }
            }
        }
        if (PlayerPrefs.GetString("Fighter2").StartsWith("Secret"))
        {
            for (int i = 0; i < SecretFighters.Length; i++)
            {
                if ("Secret" + SecretFighters[i].name == PlayerPrefs.GetString("Fighter2"))
                {
                    fighter2 = Instantiate(SecretFighters[i], spawnPoint2.position, transform.rotation).transform;
                    fighter2.name = SecretFighters[i].name;
                }
            }
        }
        fighter1Script = fighter1.GetComponent<mkPlayer>();
         fighter2Script = fighter2.GetComponent<mkPlayer>();
        fighter1Script.PN = 1;
        fighter2Script.PN = 2;
        fighter1Script.target = fighter2.gameObject;
        fighter2Script.target = fighter1.gameObject;
        fighter1.GetComponent<directionSpeaker>().PN = 1;
        fighter2.GetComponent<directionSpeaker>().PN = 2;
        fighter1Script.enabled = false;
        fighter2Script.enabled = false;
        Invoke("StartFight", 2);
        roundNum = PlayerPrefs.GetInt("round") + 1;
        roundNum -= 1;
        if (roundNum == 0)
        {
            PlayerPrefs.SetInt("tempRecord1", 0);
            PlayerPrefs.SetInt("tempRecord2", 0);
        }
        //for two sets of text, glow then outline
        roundText = GameObject.Find("Round1").GetComponent<Text>();
        roundText.text = "Round " + (roundNum + 1);
        roundText = GameObject.Find("Round2").GetComponent<Text>();
        roundText.text = "Round " + (roundNum + 1);

        roundAudioSource.clip = voiceClips[roundNum];
    }
    void StartFight()
    {
        fighter1Script.enabled = true;
        fighter2Script.enabled = true;
        if(gameMode == 0)//single player
        {
            fighter2.GetComponent<CPU>().enabled = true;
        }
        
    }
    // Update is called once per frame
    void Update()
    {
        if(lockCamera == false)
            transform.position = new Vector3(fighter1.position.x + (fighter2.position.x - fighter1.position.x) / 2, fighter1.position.y + 0.25f + (fighter2.position.y - fighter1.position.y) / 2, transform.position.z);
        if (roundEnded == false) { 
            if ((PlayerPrefs.GetInt("tempRecord1") >= 1 && fighter1.GetComponent<mkPlayer>().health > 0) || (PlayerPrefs.GetInt("tempRecord2") >= 1 && fighter2.GetComponent<mkPlayer>().health > 0))//finish him!
            {
                if (fighter1.GetComponent<mkPlayer>().health < 1)
                {
                    if (fighter1.GetComponent<mkPlayer>().female)
                        girlDied = true;
                    StopRound("tempRecord2");
                    fighter2.GetComponent<directionSpeaker>().fatalitiesEnabled = true;
                    
                    fighter1.GetComponent<mkPlayer>().doneFor = true;
                }
                else if (fighter2.GetComponent<mkPlayer>().health < 1)
                {
                    if (fighter2.GetComponent<mkPlayer>().female)
                        girlDied = true;
                    StopRound("tempRecord1");
                    fighter1.GetComponent<directionSpeaker>().fatalitiesEnabled = true;
                    
                    fighter2.GetComponent<mkPlayer>().doneFor = true;

                }
            }
            else //no one fully won the match yet
            {
                if (fighter1.GetComponent<mkPlayer>().health < 1)
                {
                    StopRound("tempRecord2");
                    fighter2.GetComponent<mkPlayer>().wonBattle = true;
                }
                else if (fighter2.GetComponent<mkPlayer>().health < 1)
                {
                    StopRound("tempRecord1");
                    fighter1.GetComponent<mkPlayer>().wonBattle = true;

                }
            }
        }
        else if(pitFatal == true)
        {
            //fighter1.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
            //fighter2.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
            Invoke("EnablePit", 0.1f);
            
        }
        if(fighter1.GetComponent<mkPlayer>().finished || fighter2.GetComponent<mkPlayer>().finished || endRound)
        {
            finishHim.SetActive(false);
            finishHer.SetActive(false);
            if (playFatality)
            {
                roundOver.SetActive(true);
                if(fatalType == 0)
                {
                    roundOver.GetComponent<Animator>().Play("RoundOverFatality");
                }
                else if (fatalType == 1)
                {
                    roundOver.GetComponent<Animator>().Play("RoundOverBabality");
                }
                else if (fatalType == 2)
                {
                    roundOver.GetComponent<Animator>().Play("RoundOverFriendship");
                }
                Invoke("Reset", 5.5f);
            }
            else
            {
                roundOver.SetActive(true);
                Invoke("Reset", 5);
            }
            
        }
        if (playFatality && fatalStarted == false)
        {
            finishHim.SetActive(false);
            finishHer.SetActive(false);
            Music.PlayOneShot(FatalJingle);
            roundOver.GetComponent<AudioSource>().clip = FatalJingle2;
            
            fatalStarted = true;
        }
    }
    void EnablePit()
    {
        fighter1.GetComponent<mkPlayer>().pitFatalEnabled = true;
        fighter2.GetComponent<mkPlayer>().pitFatalEnabled = true;
        /*if(pitFatalToDisable != null)
        {
            pitFatalToDisable.SetActive(false);
        }*/
    }
    void StopRound(string playerPrefToChange)
    {
        if(roundEnded == false)
        {
            PlayerPrefs.SetInt(playerPrefToChange, PlayerPrefs.GetInt(playerPrefToChange) + 1);
            roundEnded = true;
        }
        
        if (PlayerPrefs.GetInt(playerPrefToChange) < 2)//round1 ended
        {
            if(roundOver.activeSelf == false)
            {
                Music.Stop();
                roundOver.SetActive(true);
                Invoke("Reset", 5);
            }
        }
        else if (PlayerPrefs.GetInt(playerPrefToChange) >= 2) //final round ended
        {
            if (finishHim.activeSelf == false && girlDied == false)
            {
                Music.Stop();
                finishHim.SetActive(true);
                //Invoke("Reset", 10);
            }
            else if (finishHer.activeSelf == false && girlDied == true)
            {
                Music.Stop();
                finishHer.SetActive(true);
                //Invoke("Reset", 10);
            }
        }
    }
    public void Reset()
    {
        PlayerPrefs.SetInt("round", PlayerPrefs.GetInt("round") + 1);
        if (gameMode == 0 && PlayerPrefs.GetInt("tempRecord1") >= 2)//single player, player 1 won
        {
            PlayerPrefs.SetInt("round", 0);
            SceneManager.LoadScene("TowerScene");
        }else if(gameMode == 0 && PlayerPrefs.GetInt("tempRecord2") >= 2)//single player, cpu wins
        {
            PlayerPrefs.SetInt("round", 0);
            SceneManager.LoadScene(0);//gameover for now
            PlayerPrefs.SetInt("InTower", 0);
        }
         else if (PlayerPrefs.GetInt("tempRecord1") >= 2)//player 1 wins
        {
            PlayerPrefs.SetInt("round", 0);
            SceneManager.LoadScene(0);//gameover for now
            PlayerPrefs.SetInt("InTower", 0);
            //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else if (PlayerPrefs.GetInt("tempRecord2") >= 2)//player 2 wins
        {
            PlayerPrefs.SetInt("round", 0);
            SceneManager.LoadScene(0);//gameover for now
            PlayerPrefs.SetInt("InTower", 0);
        }
        else
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        }
        
    }
}
