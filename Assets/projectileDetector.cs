using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class projectileDetector : MonoBehaviour
{
    public CPU masterControl;
    
    private void Update()
    {
        transform.position = masterControl.transform.position;
        transform.localScale = masterControl.transform.localScale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Projectile>())
        {
            //projectile Incoming!!
            masterControl.dodgeProjectile();
        }
    }
}
