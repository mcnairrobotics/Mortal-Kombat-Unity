using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shadowSelf : MonoBehaviour
{
    public SpriteRenderer mainSprite;
    private ParticleSystemRenderer psr;
    public bool projectileEffect;
    private bool rotated;
    // Start is called before the first frame update
    void Start()
    {
        psr = GetComponent<ParticleSystemRenderer>();
        if (transform.parent.parent.localScale.x == -1 && rotated == false)
        {
            print("WTF");
            rotated = true;
            transform.Rotate(0, 0, -90);
        }
        //psr.flip = new Vector3(transform.parent.localScale.x + 0.5f, 0, transform.parent.localScale.x + 0.5f) / 2;
    }

    // Update is called once per frame
    void Update()
    {
        //psr.material.mainTexture = mainSprite.sprite.texture;
        if(transform.parent != null)
        {
            if(projectileEffect)
            {
                psr.material.SetTextureScale("_MainTex", new Vector2(transform.parent.parent.localScale.x, 1));
                if(transform.parent.GetComponentInParent<mkPlayer>().canDamage == false){
                    psr.enabled = false;
                }
                    
            }
            else
                psr.material.SetTextureScale("_MainTex", new Vector2(transform.parent.localScale.x, 1));
        }
        else
        {
            psr.material.SetTextureScale("_MainTex", new Vector2(transform.localScale.x/ Mathf.Abs(transform.localScale.x), 1));
        }
    }
}
