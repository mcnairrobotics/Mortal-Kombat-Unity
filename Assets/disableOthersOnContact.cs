using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class disableOthersOnContact : MonoBehaviour
{
    public GameObject[] othersToDisable;
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<mkPlayer>())
        {
            foreach (GameObject obj in othersToDisable)
            {
                obj.SetActive(false);
            }
        }
        
    }
}
