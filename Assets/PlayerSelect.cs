using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine;

public class PlayerSelect : MonoBehaviour
{
    public string[] usableFighters;
    public string[] secretFighters;
    public GameObject eventSystemP1;
    public GameObject eventSystemP2;
    public int lastHor1;
    public int lastVer1;
    public int lastHor2;
    public int lastVer2;
    private int playerIndex = 1;
    public int sceneLimit;
    // Start is called before the first frame update
    private void FixedUpdate()
    {
        /*if(Input.GetAxisRaw("Horizontal2") != 0 && Input.GetAxisRaw("Horizontal2") != lastHor2)
        {
            eventSystemP1.SetActive(false);
            eventSystemP2.SetActive(true);
        }
        if (Input.GetAxisRaw("Vertical2") != 0 && Input.GetAxisRaw("Vertical2") != lastVer2)
        {
            eventSystemP1.SetActive(false);
            eventSystemP2.SetActive(true);
        }
        if (Input.GetAxisRaw("Horizontal1") != 0 && Input.GetAxisRaw("Horizontal1") != lastHor1)
        {
            eventSystemP2.SetActive(false);
            eventSystemP1.SetActive(true);
        }
        if (Input.GetAxisRaw("Vertical1") != 0 && Input.GetAxisRaw("Vertical1") != lastVer1)
        {
            eventSystemP2.SetActive(false);
            eventSystemP1.SetActive(true);
        }*/
    }
    public void setGameMode(int mode)
    {
        PlayerPrefs.SetInt("gameMode", mode);
    }
    // Update is called once per frame
    public void SetFighter()
    {
        if (PlayerPrefs.GetInt("gameMode", 0) == 0)//single player
        {
            if (Input.GetButton("BL1"))
            {
                foreach (string secretChar in secretFighters)
                {
                    if (EventSystem.current.currentSelectedGameObject.name == secretChar)
                    {
                        PlayerPrefs.SetString("Fighter1", "Secret" + EventSystem.current.currentSelectedGameObject.name);
                    }
                }
            }
            else
                PlayerPrefs.SetString("Fighter1", EventSystem.current.currentSelectedGameObject.name);
            PlayerPrefs.SetString("Fighter2", usableFighters[Random.Range(0, usableFighters.Length)]);
            eventSystemP1.SetActive(false);
            eventSystemP2.SetActive(false);
            gameObject.GetComponent<Animator>().enabled = true;
            gameObject.GetComponent<Animator>().Play("StartFight");
        }
        else if (PlayerPrefs.GetInt("gameMode", 0) == 1)//multiplayer
        {
            if (playerIndex == 1)
            {
                if (Input.GetButton("BL1"))
                {
                    foreach (string secretChar in secretFighters)
                    {
                        if (EventSystem.current.currentSelectedGameObject.name == secretChar)
                        {
                            PlayerPrefs.SetString("Fighter1", "Secret" + EventSystem.current.currentSelectedGameObject.name);
                        }
                    }
                }
                else
                    PlayerPrefs.SetString("Fighter1", EventSystem.current.currentSelectedGameObject.name);
                eventSystemP1.SetActive(false);
                eventSystemP2.SetActive(true);
                playerIndex++;
            }
            else if (playerIndex == 2)
            {
                if (Input.GetButton("BL2"))
                {
                    foreach (string secretChar in secretFighters)
                    {
                        if (EventSystem.current.currentSelectedGameObject.name == secretChar)
                        {
                            PlayerPrefs.SetString("Fighter2", "Secret" + EventSystem.current.currentSelectedGameObject.name);
                        }
                    }
                }
                else
                    PlayerPrefs.SetString("Fighter2", EventSystem.current.currentSelectedGameObject.name);
                eventSystemP2.SetActive(false);
                playerIndex++;
                gameObject.GetComponent<Animator>().enabled = true;
                gameObject.GetComponent<Animator>().Play("StartFight");
            }
            else
            {

            }

        }

    }
    public void loadScene(int sceneNumber)
    {
        Time.timeScale = 1;
        if(sceneNumber == -1)
        {
            SceneManager.LoadScene(0);
        }
        if (sceneNumber == 0)
        {
            //load random scene unless on goro or shao kahn in single player
            if (PlayerPrefs.GetInt("gameMode", 0) == 0 && PlayerPrefs.GetInt("TowerPosition", 0) >= 10)
            {
                SceneManager.LoadSceneAsync(5);
            }
            else
            {
                SceneManager.LoadSceneAsync(Random.Range(1, sceneLimit));
            }

        }
        else if (SceneManager.GetActiveScene().buildIndex == 0 && PlayerPrefs.GetInt("gameMode", 0) == 0)
        {
            SceneManager.LoadSceneAsync("TowerScene");
        }
        else
            SceneManager.LoadSceneAsync(sceneNumber);
    }
    public void Quit()
    {
        Application.Quit();
    }
}
