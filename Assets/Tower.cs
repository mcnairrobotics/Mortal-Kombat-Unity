using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    public List<string> usableFighters = new List<string>();
    public string subBoss;
    public string finalBoss;
    public Sprite[] profilePictures;
    public SpriteRenderer[] towerPlacements;
    public SpriteRenderer playerIcon;
    public List<string> fightersLeft;
    public string[] towerlist;
    public Transform cameraTransform;
    // Start is called before the first frame update
    void Start()
    {
        //remaining fighters is full at beginning
        fightersLeft = new List<string>(usableFighters);
        //set towerlist length to the length of tower placements
        towerlist = new string[towerPlacements.Length] ;
        try
        {
            playerIcon.sprite = profilePictures[usableFighters.IndexOf(PlayerPrefs.GetString("Fighter1"))];
        }  
        catch(System.Exception e)
        {

        }
        PlayerPrefs.SetString("Tower" + (towerPlacements.Length - 1), "SecretReptile");
        PlayerPrefs.SetString("Tower" + (towerPlacements.Length - 2), "Goro");
        if (PlayerPrefs.GetInt("InTower", 0) == 0)
            GenerateTower();
        else
            LoadTower();
    }

    void GenerateTower()
    {
        PlayerPrefs.SetInt("TowerPosition", 0);
        for (int i=0; i< towerPlacements.Length - 2; i++)
        {
            //print(i);
            //pic random fighter
            int fighterChoice = Random.Range(0, usableFighters.Capacity-i-1);
            //print(fighterChoice);
            towerlist[i] = fightersLeft[fighterChoice];

            towerPlacements[i].sprite = profilePictures[usableFighters.IndexOf(fightersLeft[fighterChoice])];
            PlayerPrefs.SetString("Tower" + i, fightersLeft[fighterChoice]);
            //remove the fighter from the list of fighters left
            fightersLeft.RemoveAt(fighterChoice);
            
        }
        PlayerPrefs.SetString("Fighter2", PlayerPrefs.GetString("Tower" + PlayerPrefs.GetInt("TowerPosition", 0)));
        PlayerPrefs.SetInt("InTower", 1);
    }
    void LoadTower()
    {
        if (PlayerPrefs.GetInt("TowerPosition", 0) >= towerPlacements.Length-1)
            PlayerPrefs.SetInt("TowerPosition", 0);
        //print(PlayerPrefs.GetInt("TowerPosition", 0));
        PlayerPrefs.SetInt("TowerPosition", PlayerPrefs.GetInt("TowerPosition", 0)+1);
        for (int i = 0; i < towerPlacements.Length-2; i++)
        {
            //retrieve the tower char at the index
            towerlist[i] = PlayerPrefs.GetString("Tower" + i);
            towerPlacements[i].sprite = profilePictures[usableFighters.IndexOf(towerlist[i])];
        }
        Transform enemyImOn = towerPlacements[PlayerPrefs.GetInt("TowerPosition", 0)-1].transform;
        PlayerPrefs.SetString("Fighter2", PlayerPrefs.GetString("Tower" + PlayerPrefs.GetInt("TowerPosition", 0)));
        cameraTransform.position = new Vector3(cameraTransform.position.x, enemyImOn.position.y, cameraTransform.position.z);
        cameraTransform.GetComponent<Animator>().Play("TowerCameraGoUpOne");
    }
}
