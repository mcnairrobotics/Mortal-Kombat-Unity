using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CPU : MonoBehaviour
{
    private mkPlayer cs;
    private mkPlayer ts;
    private GameObject target;
    private Animator anim;
    private bool moving;
    public string projectileSpecialMoveName;
    public string secondSpecialMoveName;
    public string upCloseMove;
    public bool useUpCloseFar;
    public float difficulty = 10;
    public specialMovesScript sp;
    public bool offensive;
    public GameObject projDet;
    // Start is called before the first frame update
    void Start()
    {
        cs = gameObject.GetComponent<mkPlayer>();
        cs.isComputer = true;
        target = cs.target;
        ts = target.GetComponent<mkPlayer>();
        anim = gameObject.GetComponent<Animator>();
        sp = GameObject.Find("Special Moves").GetComponent<specialMovesScript>();
        offensive = true;
        GameObject pd = Instantiate(projDet, transform.position, transform.rotation);
        pd.GetComponent<projectileDetector>().masterControl = this;
    }

    // Update is called once per frame
    void Update()
    {
        //if player attacking
        /*if (ts.canWalk == false && ts.canDamage == true)
        {
            //player throwing a projectile?
            if (Vector3.Distance(transform.position, target.transform.position) > 1f)
            {
                anim.Play(this.name + "Crouch");
            }

        }*/
        //controlScript.canPunch = false;
        if (offensive)
        {
            //attacks
            if (cs.canPunch == true && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.15f && cs.canJumpAttack == true && cs.canWalk == true)
            {
                if (cs.canDamage == false)
                {
                    moving = false;
                }
                if (cs.anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "Flip"))
                {
                    if (Vector3.Distance(transform.position, target.transform.position) < 1.3f && transform.position.y > target.transform.position.y + 0.3f)
                    {
                        anim.Play(this.name + "JumpK");
                    }
                }
                else
                {


                    if (cs.pitFatalEnabled != true && Vector3.Distance(transform.position, target.transform.position) < 0.3f && target.GetComponent<mkPlayer>().canDamage == true && Random.Range(0.0f, 10.0f) > 4 && cs.fatalitiesEnabled != true)//if super close to opponent
                    {
                        if (Random.Range(0.0f, 20.0f) > 10 && upCloseMove != "" && useUpCloseFar == false)//do up close special move
                        {
                            anim.Play(upCloseMove);
                            moving = false;
                            sp.detectPressedKeyOrButton(cs.PN);
                        }
                        else if(ts.boss == false)//throw opponent
                        {
                            target.GetComponent<mkPlayer>().canWalk = false;
                            sp.detectPressedKeyOrButton(cs.PN);
                            anim.Play(this.name + "Throw");
                            gameObject.GetComponent<AudioSource>().PlayOneShot(cs.throwSound);
                            target.GetComponent<Animator>().Play(target.name + "DT");
                            if (target.GetComponent<mkPlayer>().crouch <= 0)
                                target.GetComponent<mkPlayer>().health -= 5;
                            moving = false;
                        }

                    }
                    else if (cs.pitFatalEnabled != true && Vector3.Distance(transform.position, target.transform.position) < 0.7f && target.GetComponent<mkPlayer>().crouch <= 0 && target.GetComponent<mkPlayer>().canDamage == true && Random.Range(0.0f, 10.0f) > 4)//kick opponent
                    {
                        if (Random.Range(0.0f, 10.0f) > 4)
                            anim.Play(this.name + "HK");
                        else
                            anim.Play(this.name + "Sweep");
                        moving = false;
                        sp.detectPressedKeyOrButton(cs.PN);
                    }
                    else if (Vector3.Distance(transform.position, target.transform.position) < 0.5f && (target.GetComponent<mkPlayer>().crouch >= 0 || target.GetComponent<mkPlayer>().doneFor) && target.GetComponent<mkPlayer>().canDamage == true && Random.Range(0.0f, 10.0f) > 5)//uppercut opponent
                    {
                        anim.Play(this.name + "Upper");
                        moving = false;
                        sp.detectPressedKeyOrButton(cs.PN);
                    }
                    else if (Vector3.Distance(transform.position, target.transform.position) > 1f && Random.Range(0.0f, 20.0f) > 19.93)
                    {
                        if (Random.Range(0.0f, 20.0f) > 10 && projectileSpecialMoveName != "")
                        {
                            anim.Play(projectileSpecialMoveName);
                            moving = false;
                            sp.detectPressedKeyOrButton(cs.PN);
                        }else if (Random.Range(0.0f, 20.0f) > 15 && upCloseMove != "" && useUpCloseFar == true)//do up close special move
                        {
                            anim.Play(upCloseMove);
                            moving = false;
                            sp.detectPressedKeyOrButton(cs.PN);
                        }
                        else if (secondSpecialMoveName != "")
                        {
                            anim.Play(secondSpecialMoveName);
                            moving = false;
                            sp.detectPressedKeyOrButton(cs.PN);
                        }

                    }
                }
            }
            else if (((int)(Mathf.Round(Vector3.Distance(transform.position, target.transform.position) * 10f)) % 2) == 1 || moving == true)//Walk Forward
            {
                //print(((int)(Mathf.Round(Vector3.Distance(transform.position, target.transform.position) * 10f)) % 2));
                cs.moveX = 1 * transform.localScale.x;
                moving = true;
                if (Random.Range(0.0f, 30.0f) > 29.93)//Jump!!
                {
                    cs.crouch = 1;
                }
                else
                {
                    cs.crouch = 0;
                }
            }
            else
            {
                cs.moveX = 0;
            }
        }
        else
        {
            cs.crouch = -1;
        }
       
        
        }
    public void dodgeProjectile()
    {
        if(!cs.doneFor)
        {
            int dodgeChoice = Random.Range(0, 10);
            if (dodgeChoice > 6)
            {
                print("crouch");
                offensive = false;
                cs.canBlock = true;
                cs.crouch = -1;
                anim.Play(this.name + "Crouch");
                Invoke("getBackIntoOffense", 1f);
            }
            if (dodgeChoice > 4)
            {
                //offensive = false;
                cs.crouch = 1;
                Invoke("getBackIntoOffense", .5f);
            }
            /*  else if (dodgeChoice > 5)
              {
                  offensive = false;
                  anim.Play(this.name + "Block");
                  Invoke("getBackIntoOffense", 1f);
              }*/
        }


    }
    public void getBackIntoOffense()
    {
        offensive = true;
        cs.crouch = 0;
        //anim.Play(this.name + "Idle");
    }
}

