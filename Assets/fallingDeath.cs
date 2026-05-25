using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fallingDeath : MonoBehaviour
{
    public bool female;
    public AudioClip[] MaleSounds;
    public AudioClip[] FemaleSounds;
    public int Frame;
    public Sprite[] FallingClips;
    private Animator anim;
    private AudioSource sound;
    private SpriteRenderer sprite;
    public mkPlayer formerSelf;
    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        sound = gameObject.GetComponent<AudioSource>();
        sprite = gameObject.GetComponent<SpriteRenderer>();
        if (female)
        {
            MaleSounds = FemaleSounds;
        }
        sound.PlayOneShot(MaleSounds[0]);
    }

    // Update is called once per frame
    void Update()
    {
        sprite.sprite = FallingClips[Frame];
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name == "DeathPit")
        {
            sound.Stop();
            anim.Play("HitTheGround");
            sound.PlayOneShot(MaleSounds[1]);
            formerSelf.FuckingDieAlready = true;
            gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
        
    }
}
