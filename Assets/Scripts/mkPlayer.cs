using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class mkPlayer : MonoBehaviour{

    private Rigidbody rb;
    public float speed;
    public float moveX;
    public bool isComputer;
    private float jumpx;
    private float moveZ = 0;//basically unused
    public float crouch;
    public Animator anim;
    public bool canWalk = true;
    public bool canBlock = false;
    public bool canPunch = true;
    public bool canDamage = true;
    public bool throwedGuySeen = true;// left in for animator
    public bool canThrow;
    public GameObject enemyToThrow;
    public Transform throwSpot;
    private int punchType;
    private int kickType;
    public int DamageLevel;
    public float health = 10;
    public bool jumping;
    private float jumpTimer;
    public GameObject target;//thing to look towards
    public int PN;
    public Transform explosionPos;
    public AudioClip uppercutted;
    public AudioClip roundhoused;
    public AudioClip swept;
    public AudioClip getOverHere;
    public AudioClip blockSound;
    public AudioClip throwSound;
    public AudioClip screaming;
    private Slider healthBar;
    private Text PName;
    private float MaxHealth;
    public bool wonBattle;
    public bool doneFor;
    public bool finished;
    public float maxSpeed = 200;
    public bool jumpCooldown;
    public PhysicsMaterial frictionMaterial;
    public PhysicsMaterial noFrictionMaterial;
    public GameObject bloodSplatterLight;
    public GameObject bloodSlash;
    public GameObject bloodBig;
    public bool noJumpCHeck;
    public bool blocking;
    int jumpCount = 0;
    public bool canJumpAttack = true;
    private string lastAnim;
    public GameObject rollingHead;
    public Sprite headSprite;
    public bool female;
    public string airThrowAnim;
    public GameObject Falling;
    public Sprite[] FallingClips;
    private Vector3 startingPos;
    public bool FuckingDieAlready;
    public bool fatalitiesEnabled;
    public bool pitFatalEnabled;
    public GameObject acidSplash;
    public Sprite torsoSprite;
    public GameObject legs;
    public GameObject subzeroTornado;
    public bool slippingOnIce;
    public GameObject newLegs;
    private GameObject newHead;
    public bool boss;
    private bool fatalCombo;
    //public Slider healthBar;
    // Start is called before the first frame update
    void Start()
    {
        MaxHealth = health;
        PName = GameObject.Find("P" + PN + "Name").GetComponent<Text>();
        GameObject.Find("P" + PN + "NameYel").GetComponent<Text>().text = name;
        //P2NameYel
        PName.text = name;
        healthBar = GameObject.Find("P" + PN + "Health").GetComponent<Slider>();
        anim = gameObject.GetComponent<Animator>();
      rb = gameObject.GetComponent<Rigidbody>();
        startingPos = transform.position;
      //healthBar.maxValue = health;
    }

    // Update is called once per frame
    void Update()
    {
        if(FuckingDieAlready == true)
        {
            anim.Play(this.name + "DD");
        }
        if(canDamage == false && health > 0)
            gameObject.GetComponent<SpriteRenderer>().enabled = true;
        if (jumpTimer > 0.07f && jumpCooldown == true && noJumpCHeck== false)
        {
            jumping = false;
            jumpCooldown = false;
            canWalk = true;
            canJumpAttack = true;
        }
        else if(jumpCooldown == true)
        {
            jumpTimer += Time.deltaTime;
        }
        if(rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
        }
        if (doneFor == true && (anim.GetInteger("Dead") == 0 || anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "Idle")))
        {
            canWalk = false;
            canPunch = false;
            //GameObject WinText = GameObject.Find(gameObject.name + "Wins");
            //WinText.transform.GetChild(0).gameObject.SetActive(true);
            if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1 && !anim.IsInTransition(0))
            {
                anim.Play(this.name + "Dizzy");
                
                //doneFor = false;
            }
            if (anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "Dizzy"))
                anim.SetInteger("Dead", 1);
        }
        else if(doneFor && canDamage == false && anim.GetInteger("Dead") == 1 && !anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "Dizzy") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1 && !anim.IsInTransition(0))
        {
            if(!(fatalCombo && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.5))
            {
                GameObject WinText = GameObject.Find(target.name + "Wins");
                WinText.transform.GetChild(0).gameObject.SetActive(true);
                target.GetComponent<mkPlayer>().wonBattle = true;
                finished = true;
            }
            
        }
        if (health > 0 && noJumpCHeck == false)
        {
            //healthBar.value = health;
            if(wonBattle == true)
            {
                canWalk = false;
                canPunch = false;
                canDamage = false;
                GameObject WinText = GameObject.Find(gameObject.name + "Wins");
                WinText.transform.GetChild(0).gameObject.SetActive(true);
                if (anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "Walk") || (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1 && !anim.IsInTransition(0)))
                    anim.Play(this.name + "Win");
            }
            if (target.GetComponent<mkPlayer>().throwedGuySeen == false)
            {
                canBlock = false;
            }
            if (canBlock == true && Input.GetButton("BL" + PN) && !(Input.GetButton("LP" + PN) || Input.GetButton("LK" + PN)))
            {
                //flip sprite code 
                if (target.transform.position.x < transform.position.x)
                { // face left
                    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                if (target.transform.position.x >= transform.position.x)
                { // face right
                    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                if (isComputer == false)
                    crouch = Input.GetAxisRaw("Vertical" + PN);
                if (PN == 2)
                    crouch = Mathf.RoundToInt(crouch);

                if (crouch < 0)
                {
                    anim.Play(this.name + "CrouchBlock");
                }
                else
                {
                    anim.Play(this.name + "Block");
                }
            }
            else if(canBlock == true && Input.GetButtonUp("BL" + PN))
            {
                if (crouch < 0)
                {
                    anim.Play(this.name + "Crouch");
                }
                else
                {
                    anim.Play(this.name + "Idle");
                }
            }
            if (canWalk == true)
            {
                punchType = 0;
                kickType = 0;
                //movement code
                if (isComputer == false)
                    crouch = Input.GetAxisRaw("Vertical" + PN);
                if(PN == 2)
                    crouch = Mathf.RoundToInt(crouch);
                if (crouch > -0.001 && jumping == false)//if not jumping or crouching
                {
                    if (isComputer == false)
                        moveX = Input.GetAxisRaw("Horizontal" + PN);
                    if (PN == 2)
                        moveX = Mathf.RoundToInt(moveX);
                    GameObject.Find("Special Moves").GetComponent<specialMovesScript>().move1X = moveX + "" + PN;
                    //makes it so player never standing on another
                    if(transform.position.x >= (target.transform.position.x - 0.21f) && transform.position.x <= (target.transform.position.x + 0.21f) && target.GetComponent<mkPlayer>().jumping == false)
                    {
                        moveX = -2 * transform.localScale.x;
                        target.GetComponent<mkPlayer>().moveX = -10 * target.transform.localScale.x;
                    }
                    rb.linearVelocity = new Vector3((moveX + Mathf.Abs(moveX * 0.15f)*transform.localScale.x) * speed, rb.linearVelocity.y, moveZ * speed);
                    anim.SetFloat("Speed", (moveX + Mathf.Abs(moveX * 0.15f) * transform.localScale.x) * transform.localScale.x);
                }
                else if (crouch > -0.001 && jumping == true)//else if jumping
                {
                    rb.linearVelocity = new Vector3(Mathf.Round(moveX) * speed*1.2f, rb.linearVelocity.y, moveZ * speed);
                }
                //flip sprite code 
                if (target.transform.position.x < transform.position.x)
                { // face left
                    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                if (target.transform.position.x >= transform.position.x)
                { // face right
                    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                
                if(crouch < 0 && jumping == false)
                {
                    anim.Play(this.name + "Crouch");
                }
                else{
                if (moveX != 0)
                {
                    if(jumping == true && jumpCooldown == false)
                    {
                        jumpx = moveX;//
                        if (anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "Flip") || (anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "JumpLand") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f))
                            anim.Play(this.name + "Flip");
                        else
                            anim.Play(this.name + "JumpLand");
                        }       
                     else if(jumpCooldown == false)
                    {
                        anim.Play(this.name + "Walk");
                    }

                }

                    if ((crouch > 0) && jumping == false && jumpCooldown == false && fatalitiesEnabled == false)
                {
                    jumping = true;
                        jumpCount += 1;
                        if(jumpCount < 2)
                        {
                            anim.Play(this.name + "Jump");
                            if (boss)//make boss jump higher, cause they weigh more presumably
                            {
                                rb.AddForce(Vector3.up * 400 * speed);//200
                                rb.AddForce(Vector3.right * 4);
                            }
                            else
                            {
                                rb.AddForce(Vector3.up * 200 * speed);//200
                                rb.AddForce(Vector3.right * 2);
                            }
                            
                        }
                    
                    
                }
                else if (moveX == 0 && jumping == false && jumpCooldown == false)
                    {
                        anim.Play(this.name + "Idle");
                    }
                }
            }
            if (canPunch == true && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.2f && canJumpAttack == true && isComputer == false)
            {
                if (airThrowAnim != "" && (target.GetComponent<mkPlayer>().jumping == true || target.GetComponent<mkPlayer>().canDamage == false) && jumping == true && Input.GetButtonDown("BL" + PN) && Vector3.Distance(transform.position, target.transform.position) < 1f && target.GetComponent<Animator>().enabled == true)//throw opponent
                {
                    target.GetComponent<mkPlayer>().canWalk = false;
                    anim.Play(this.name + airThrowAnim);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(throwSound);
                    target.GetComponent<Animator>().Play(target.name + "DT");
                    target.GetComponent<mkPlayer>().health -= 2;

                }
                //print("jumpkicking");
                if ((Input.GetButtonDown("HK" + PN) || Input.GetButtonDown("LK" + PN)) && jumping == true && jumpCooldown == false && canJumpAttack == true)
                {
                    
                    if (moveX == 0)
                    {
                        
                        anim.Play(this.name + "JumpSK");
                    }
                        
                    else
                        anim.Play(this.name + "JumpK");

                }
                else if ((Input.GetButtonDown("HP" + PN) || Input.GetButtonDown("LP" + PN)) && jumping == true && jumpCooldown == false && canJumpAttack == true)
                {
                    anim.Play(this.name + "JumpP");

                }
                
                else
                {

                    //attacks
                    if (Input.GetButtonDown("HP" + PN) && crouch < 0)
                    {
                        anim.Play(this.name + "Upper");
                    }
                        else {
                        //&& Vector3.Distance(transform.position, target.transform.position) < 0.25f && target.GetComponent<mkPlayer>().canDamage == true
                        if (Input.GetButtonDown("HP" + PN) && punchType < 4 && anim.GetCurrentAnimatorStateInfo(0).IsName("JaxThrow") && canPunch)//multi throw opponent for jax
                        {
                            punchType += 1;
                            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
                            target.GetComponent<mkPlayer>().canWalk = false;
                            anim.Play(this.name + "Throw2");
                            gameObject.GetComponent<AudioSource>().PlayOneShot(throwSound);
                            target.GetComponent<Animator>().Play(target.name + "DT");
                            if (target.GetComponent<mkPlayer>().crouch <= 0)
                                target.GetComponent<mkPlayer>().health -= 5;

                        }
                        else if (Input.GetButtonDown("HP" + PN) && punchType < 4 && anim.GetCurrentAnimatorStateInfo(0).IsName("JaxThrow2") && canPunch)//multi throw opponent for jax
                        {
                            punchType += 1;
                            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
                            target.GetComponent<mkPlayer>().canWalk = false;
                            anim.Play(this.name + "Throw");
                            gameObject.GetComponent<AudioSource>().PlayOneShot(throwSound);
                            target.GetComponent<Animator>().Play(target.name + "DT");
                            if (target.GetComponent<mkPlayer>().crouch <= 0)
                                target.GetComponent<mkPlayer>().health -= 5;

                        }
                        else if(Input.GetButtonDown("HP" + PN) && Vector3.Distance(transform.position, target.transform.position) < 0.65f && target.GetComponent<mkPlayer>().canWalk == true)//quick elbow
                        {
                            anim.Play(this.name + "QP");
                        }
                        else if (Input.GetButtonDown("HP" + PN) && punchType % 2 == 0)
                                {
                                    anim.Play(this.name + "HP1");
                                    punchType += 1;

                                }
                                else if (Input.GetButtonDown("HP" + PN) && punchType % 2 == 1)
                                {
                                    anim.Play(this.name + "HP2");
                                    punchType = 0;

                                }
                            }
                    if (Input.GetButtonDown("LP" + PN) && crouch < 0)
                    {
                        anim.Play(this.name + "CrouchP");
                    }
                    else if(!Input.GetButton("BL" + PN))
                    {
                        if (Input.GetButtonDown("LP" + PN) && (Vector3.Distance(transform.position, target.transform.position) < 0.25f || (boss && Vector3.Distance(transform.position, target.transform.position) < 0.35f)) && target.GetComponent<mkPlayer>().boss == false && target.GetComponent<mkPlayer>().canDamage == true && target.GetComponent<Animator>().enabled == true)//throw opponent
                        {
                            target.GetComponent<mkPlayer>().canWalk = false;
                            anim.Play(this.name + "Throw");
                            gameObject.GetComponent<AudioSource>().PlayOneShot(throwSound);
                            target.GetComponent<Animator>().Play(target.name + "DT");
                            if(target.GetComponent<mkPlayer>().crouch <= 0)
                                target.GetComponent<mkPlayer>().health -= 5;

                        }
                        else if (Input.GetButtonDown("LP" + PN) && punchType % 2 == 0)
                        {
                            anim.Play(this.name + "LP1");
                            punchType += 1;

                        }
                        else if (Input.GetButtonDown("LP" + PN) && punchType % 2 == 1)
                        {
                            anim.Play(this.name + "LP2");
                            punchType = 0;

                        }
                    }
                    if (Input.GetButtonDown("HK" + PN) && canJumpAttack == true)
                        {
                        if (crouch < 0)
                        {
                            anim.Play(this.name + "CrouchK");
                        }
                        else
                        {

                            
                            if ((moveX * transform.localScale.x) < 0 )
                            {
                                anim.Play(this.name + "RHK");
                            }
                            else if(punchType < 1 && anim.GetCurrentAnimatorStateInfo(0).IsName("BarakaQK") && canPunch)                            // Baraka Double Kick
                            {
                                anim.Play(this.name + "QK2");
                            }
                            else if (Input.GetButtonDown("HK" + PN) && Vector3.Distance(transform.position, target.transform.position) < 0.55f && target.GetComponent<mkPlayer>().canDamage == true)//quick kick
                            {
                                anim.Play(this.name + "QK");
                            }
                            else
                            {
                                anim.Play(this.name + "HK");
                            }
                        }

                        }
                    if (Input.GetButtonDown("LK" + PN) && canJumpAttack == true)
                    {
                        if (crouch < 0)
                        {
                            anim.Play(this.name + "CrouchK");
                        }
                        else if (!Input.GetButton("BL" + PN))
                        {


                            if ((moveX * transform.localScale.x) < 0 && canJumpAttack == true)
                            {
                                anim.Play(this.name + "Sweep");
                            }
                            else if (punchType < 1 && anim.GetCurrentAnimatorStateInfo(0).IsName("BarakaQK") && canPunch)                            // Baraka Double Kick
                            {
                                anim.Play(this.name + "QK2");
                            }
                            else if (Input.GetButtonDown("LK" + PN) && Vector3.Distance(transform.position, target.transform.position) < 0.55f && target.GetComponent<mkPlayer>().canDamage == true)//quick kick
                            {
                                anim.Play(this.name + "QK");
                            }
                            else
                            {
                                anim.Play(this.name + "LK");
                            }
                        }

                    }
                    /*
                    if (Input.GetButtonDown("Punch")  && canThrow == true)//throw//&& punchType > 1
                    {
                        anim.Play("PT1");
                        //enemyToThrow.GetComponent<Animator>().Play("WD1");
                        //enemyToThrow.GetComponent<Enemy>().DamageLevel = 3;

                    }
                    if (Input.GetButtonDown("Kick") && kickType == 0)
                    {
                        anim.Play("PK1");
                        kickType = 1;

                    }
                    else if (Input.GetButtonDown("Kick") && kickType == 1)
                    {
                        anim.Play("PK2");
                        kickType = 0;

                    }
                    */


                }

            }
            else if(canPunch == true && canJumpAttack == true && isComputer == false)
            {
                if ((Input.GetButtonDown("HK" + PN) || Input.GetButtonDown("LK" + PN)) && jumping == true && jumpCooldown == false && canJumpAttack == true)
                {
                  

                }
                else
                {
                    if (Input.GetButtonDown("HK" + PN) && (jumping == false) && jumpCooldown == false && canJumpAttack == true)
                    {
                        if (crouch < 0)
                        {
                            //anim.Play(this.name + "CrouchK");
                        }
                        else
                        {


                            if ((moveX * transform.localScale.x) < 0 && canJumpAttack == true)
                            {
                                anim.Play(this.name + "RHK");
                            }
                            else
                            {
                                //anim.Play(this.name + "HK");
                            }
                        }

                    }
                    if (Input.GetButtonDown("LK" + PN) && (jumping == false) && jumpCooldown == false && canJumpAttack == true)
                    {
                        if (crouch < 0)
                        {
                            //anim.Play(this.name + "CrouchK");
                        }
                        else
                        {


                            if ((moveX * transform.localScale.x) < 0 && canJumpAttack == true && !Input.GetButton("BL" + PN) && canPunch == true)
                                {
                                anim.Play(this.name + "Sweep");
                            }
                            else
                            {
                                //anim.Play(this.name + "LK");
                            }
                        }

                    }
                }
                
            }
        }
        if (health < 1 && health != -100)
        {
            if ((anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.4f && !anim.IsInTransition(0)) || anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "Idle"))
            {
                anim.Play(this.name + "DD");
                health = -100;
            }
                
            //Destroy(gameObject, 2f);
        }
        if (throwedGuySeen == false)
        {
            target.transform.position = explosionPos.position;
            target.transform.localScale = new Vector3(target.transform.localScale.x/Mathf.Abs(target.transform.localScale.x) * explosionPos.localScale.x, target.transform.localScale.y, target.transform.localScale.z);
            //target.GetComponent<BoxCollider>().
        }
        else if(enemyToThrow != null)
        {
            enemyToThrow.SetActive(true);
        }
    }



    /*
     *  ---DAMAGE CODE--- 
     * 
     * 
     * 
    */
    void OnCollisionEnter(Collision other)
    {
        gameObject.GetComponent<Rigidbody>().useGravity = true;
        jumpCount = 0;
        if ((canDamage == false || anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "DT")) && wonBattle == false && health > 0 && noJumpCHeck == false && !anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "GetUp") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.2f)
        {
            anim.Play(this.name + "GetUp");
            gameObject.GetComponent<MilkShake.Demo.ShakeButton>().UIShakeOnce();
            jumpCooldown = true;
            //if (jumpTimer > 0)
             jumpTimer = -0.7f;
        }
        else
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.y, 0.01f, moveZ * speed);
        }
        if (noJumpCHeck == true)
        {
            jumping = false;
            noJumpCHeck = false;
        }
        else if (jumping == true)
        {
            bool wallTouching;
            if (other.collider.material.dynamicFriction < 0.2)
            {
                //gameObject.GetComponent<BoxCollider>().material = noFrictionMaterial;
                //anim.Play(this.name + "Flip");
                //moveX = -10;
                //target.GetComponent<mkPlayer>().moveX = -10 * target.transform.localScale.x;
                //target.GetComponent<Rigidbody>().velocity = new Vector3((moveX + Mathf.Abs(moveX * 0.15f) * transform.localScale.x) * speed, rb.velocity.y, moveZ * speed);
                rb.linearVelocity = new Vector3((moveX + Mathf.Abs(moveX * 0.15f) * transform.localScale.x) * speed, rb.linearVelocity.y, moveZ * speed);
                wallTouching = true;
            }
            else if (other.gameObject == target && target.GetComponent<mkPlayer>().jumping == false && target.GetComponent<mkPlayer>().canDamage == true)
            {
                anim.Play(this.name + "JumpLand");
                moveX = -3f * target.transform.localScale.x;
                target.GetComponent<Rigidbody>().linearVelocity = new Vector3((moveX + Mathf.Abs(moveX * 0.15f) * transform.localScale.x) * speed, target.GetComponent<Rigidbody>().linearVelocity.y, moveZ * speed);
                moveX = -1f * transform.localScale.x;
                rb.linearVelocity = new Vector3((moveX + Mathf.Abs(moveX * 0.15f) * transform.localScale.x) * speed, rb.linearVelocity.y, moveZ * speed);
                canPunch = false;
                canJumpAttack = false;
                if (Input.GetAxisRaw("Vertical" + PN) == 0)
                    jumpCooldown = true;
                //if (jumpTimer > 0)
                //    jumpTimer = 0;
                //
            }
            else if(throwedGuySeen == false && airThrowAnim != "")
            {
                anim.Play(this.name + airThrowAnim);
                target.GetComponent<Animator>().Play(target.name + "DT");
            }
            else if (other.gameObject == target && canDamage == true)
            {
                anim.Play(this.name + "Flip");
                canPunch = false;
                canJumpAttack = false;
            }
            else
            {
                if (canDamage == true)
                {
                    //gameObject.GetComponent<BoxCollider>().material = noFrictionMaterial;
                    jumpCooldown = true;
                    if (canPunch == false)
                    {
                        anim.Play(this.name + "Idle");
                        //anim.Play(this.name + "Crouch");
                    }
                    else if (moveX == 0)
                        anim.Play(this.name + "Idle");
                    else
                        anim.Play(this.name + "JumpLand");

                    if (jumpTimer > 0)
                        jumpTimer = 0;
                }
                else
                {
                    //gameObject.GetComponent<BoxCollider>().material = noFrictionMaterial;
                    jumpCooldown = true;
                    if (jumpTimer > 0)
                        jumpTimer = 0;
                }
            }


        }
    }

    /* private void OnCollisionExit(Collision collision)
     {
         gameObject.GetComponent<BoxCollider>().material = frictionMaterial;
     }

     */
    [System.Obsolete]
    void OnTriggerEnter(Collider other)
    {
        
        int gbAdd = GameObject.Find("Special Moves").GetComponent<specialMovesScript>().gbAdd;
        
        if (GameObject.Find("Special Moves").GetComponent<specialMovesScript>().globalInput[gbAdd] == "0")
        {
            gbAdd -= 1;
        }
        if(blocking == true && other.GetComponent<BoxCollider>().isTrigger == true)
        {
            if (other.gameObject.name == "SweepKick" && crouch >= 0 && boss == false)
            {
                other.gameObject.GetComponent<AudioSource>().Play();
                gameObject.GetComponent<AudioSource>().PlayOneShot(swept);

                canWalk = false;
                moveX = 1;
                anim.Play(this.name + "DS");
                //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f);
                DamageLevel = 0;
                health -= 2;
            }
            else if (other.gameObject.name == "RoundhouseKick" || other.gameObject.name == "Uppercut")
            {
                gameObject.GetComponent<AudioSource>().PlayOneShot(blockSound);
                rb.AddExplosionForce(30, explosionPos.position, 50, 0.01f);
                health -= 1f;
            }
            else
            {
                gameObject.GetComponent<AudioSource>().PlayOneShot(blockSound);
                rb.AddExplosionForce(10, explosionPos.position, 50, 0.01f);
                health -= 0.5f;
            }
            
        }
        //if you attacked last and can't punch don't take damage?
        else if (GameObject.Find("Special Moves").GetComponent<specialMovesScript>().globalInput[gbAdd] == PN.ToString() && canPunch == false)
        {
            //ignore damage :)
        }
        else
        {
            if (slippingOnIce)
                canDamage = true;
            //canDamage = false;
            canPunch = false;
            canWalk = false;
            if ((other.gameObject.name == "HighKick" || other.gameObject.name == "LowPunch" || other.gameObject.name == "LowKick") && canDamage == true && target.GetComponent<mkPlayer>().canDamage == true && crouch < 0)
            {
                other.gameObject.GetComponent<AudioSource>().Play();
                gameObject.GetComponent<AudioSource>().Play();

                canWalk = false;
                moveX = 1;
                anim.Play(this.name + "DCP");
                rb.AddExplosionForce(50, explosionPos.position, 50, 0.01f);
                DamageLevel = 0;
                health -= 3;
            }
            else if(!other.gameObject.transform.IsChildOf(this.transform))
            {
                
                if (other.gameObject.name == "HighPunchP1" && canDamage == true && target.GetComponent<mkPlayer>().canDamage == true && jumping == false)
            {

                other.gameObject.GetComponent<AudioSource>().Play();
                Instantiate(bloodSplatterLight, new Vector3(transform.position.x+0.1f, transform.position.y+0.45f, transform.position.z), transform.rotation);
                gameObject.GetComponent<AudioSource>().Play();

                if (DamageLevel % 8 == 7)//reeling in pain
                {
                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DR");
                    rb.AddExplosionForce(200, explosionPos.position, 50, 0.01f);
                    DamageLevel = 0;
                }
                else
                {
                    anim.Play(this.name + "DHP");
                    DamageLevel += 1;
                    health -= 1;
                }
            }
            if (other.gameObject.name == "LowPunch" && canDamage == true && target.GetComponent<mkPlayer>().canDamage == true && jumping == false)
            {
                other.gameObject.GetComponent<AudioSource>().Play();
                gameObject.GetComponent<AudioSource>().Play();
                if (DamageLevel % 8 == 7)//reeling in pain
                {
                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DR");
                    rb.AddExplosionForce(200, explosionPos.position, 50, 0.01f);
                    DamageLevel = 0;
                }
                else
                {
                    anim.Play(this.name + "DLP");
                    DamageLevel += 1;
                    health -= 1;
                }
            }
                if (other.gameObject.name == "IceTornado" && other.gameObject != subzeroTornado)
                {
                        print("Frozen " + name);
                        gameObject.GetComponent<SpriteRenderer>().material.color = (new Color32(4, 192, 255, 255));
                        //gameObject.GetComponent<SpriteRenderer>().material.SetColor("_Color", Color.blue);
                        //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                        //gameObject.GetComponent<AudioSource>().PlayOneShot(uppercutted);
                        //anim.speed = 0;
                        anim.enabled = false;
                        rb.constraints = RigidbodyConstraints.FreezeAll;
                        canWalk = false;
                        moveX = 1;
                        other.gameObject.GetComponent<AudioSource>().Play();
                        BoxCollider[] collidersToDisable = gameObject.GetComponentsInChildren<BoxCollider>();
                        foreach (BoxCollider trigger in collidersToDisable)
                        {
                            if (trigger.gameObject != this.gameObject)
                                trigger.gameObject.SetActive(false);
                        }
                        //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                        //rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);

                        DamageLevel = 0;
                        Invoke("Unfreeze", 3);
                }
                if (other.gameObject.name == "Ice" && other.gameObject != subzeroTornado)
                {
                    if (anim.enabled)//if not frozen . . .
                    {
                        //print("Frozen " + name);
                        gameObject.GetComponent<SpriteRenderer>().material.color = (new Color32(4, 192, 255, 255));
                        //gameObject.GetComponent<SpriteRenderer>().material.SetColor("_Color", Color.blue);
                        //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                        //gameObject.GetComponent<AudioSource>().PlayOneShot(uppercutted);
                        //anim.speed = 0;
                        anim.enabled = false;
                        rb.constraints = RigidbodyConstraints.FreezeAll;
                        canWalk = false;
                        moveX = 1;
                        other.gameObject.GetComponent<AudioSource>().Play();
                        BoxCollider[] collidersToDisable = gameObject.GetComponentsInChildren<BoxCollider>();
                        foreach (BoxCollider trigger in collidersToDisable)
                        {
                            if (trigger.gameObject != this.gameObject)
                                trigger.gameObject.SetActive(false);
                        }
                        //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                        //rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);

                        DamageLevel = 0;
                        Invoke("Unfreeze", 3);
                        //health -= 8;
                    }
                    else if(doneFor == false)//if you are frozen, unfreeze and freeze opponent!
                    {
                        Unfreeze();
                        //opponent becomes frozen
                        target.GetComponent<SpriteRenderer>().material.color = (new Color32(4, 192, 255, 255));
                        target.GetComponent<Animator>().enabled = false;
                        target.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                        mkPlayer targetScript = target.GetComponent<mkPlayer>();
                        targetScript.canWalk = false;
                        targetScript.moveX = 1;
                        BoxCollider[] collidersToDisable = target.GetComponentsInChildren<BoxCollider>();
                        foreach (BoxCollider trigger in collidersToDisable)
                        {
                            if (trigger.gameObject != target.gameObject)
                                trigger.gameObject.SetActive(false);
                        }
                        targetScript.DamageLevel = 0;
                        targetScript.Invoke("Unfreeze", 3);
                    }

                }
                else if((other.gameObject != target && other.gameObject.name != "IceTornado" && other.gameObject.name != "Pool Of Acid"  && other.gameObject.name != "FanRaise" && other.gameObject.name != "Spikes") || gameObject.GetComponent<Collider>().enabled == false)//if hit or thrown
                {
                    Unfreeze();
                }
                
                if (other.gameObject.name == "Uppercut" && canDamage == true && target.GetComponent<mkPlayer>().canDamage == true)
            {
                other.gameObject.GetComponent<AudioSource>().Play();
                Instantiate(bloodBig, new Vector3(transform.position.x+0.1f, transform.position.y+0.45f, transform.position.z), transform.rotation);
                gameObject.GetComponent<AudioSource>().PlayOneShot(uppercutted);

                canWalk = false;
                moveX = 1;
                    if (pitFatalEnabled)
                    {

                        rb.constraints = RigidbodyConstraints.None;  
                        //pit fatal force
                        Invoke("fallOffPit", 0.2f);
                }
                    rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    anim.Play(this.name + "DFB");
                DamageLevel = 0;
                health -= 5;

            }
                if (other.gameObject.name == "Ball" && target.GetComponent<mkPlayer>().canDamage == true && !anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "DT"))
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(swept);
                    gameObject.GetComponent<Collider>().enabled = false;
                    canWalk = false;
                    moveX = 1;
                    rb.AddExplosionForce(30, explosionPos.position, 50, 12f, ForceMode.Impulse);
                    rb.AddExplosionForce(-16, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    anim.Play(this.name + "DT");
                    DamageLevel = 0;
                    health -= 3;

                }
                if (other.gameObject.name == "ReptileBall" && target.GetComponent<mkPlayer>().canDamage == true && !anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "DT"))
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(swept);
                    //gameObject.GetComponent<Collider>().enabled = false;
                    canWalk = false;
                    //moveX = 1;
                    rb.AddExplosionForce(200 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(-80 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    /*rb.AddExplosionForce(100 / 40, explosionPos.position, 50, 12f, ForceMode.Impulse);
                    //rb.AddExplosionForce(-75 / 40, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    rb.AddExplosionForce(100 / 40, explosionPos.position, 50, 12f, ForceMode.Impulse);
                    //rb.AddExplosionForce(-75 / 40, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    rb.AddExplosionForce(100 / 40, explosionPos.position, 50, 12f, ForceMode.Impulse);
                    rb.AddExplosionForce(100 / 40, explosionPos.position, 50, 12f, ForceMode.Impulse);*/
                    anim.Play(this.name + "DT");
                    DamageLevel = 0;
                    health -= 3;

                }
                if (other.gameObject.name == "HeadSmash" && canDamage == true && target.GetComponent<mkPlayer>().canDamage == true)
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(uppercutted);

                    canWalk = false;
                    moveX = 1;
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    anim.Play(this.name + "Dizzy");
                    DamageLevel = 0;
                    health -= 2;

                }
                if (other.gameObject.name == "BallBuster" && target.GetComponent<mkPlayer>().canDamage == true && female == false)
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(uppercutted);

                    canWalk = false;
                    moveX = 1;
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    gameObject.GetComponent<MilkShake.Demo.ShakeButton>().UIShakeOnce();
                    anim.Play(this.name + "Balls");
                    DamageLevel = 0;
                    health -= 2;

                }
                if (other.gameObject.name == "FanRaise")
                {
                    slippingOnIce = true;
                    canWalk = false;
                    anim.Play(this.name + "DR");
                    rb.useGravity = false;
                    rb.AddForce(new Vector3(-300*transform.localScale.x, 300, 0));
                    //rb.constraints = RigidbodyConstraints.FreezeAll;
                    //transform.position = Vector3.Lerp(new Vector3(-30*transform.localScale.x+ transform.position.x, 30+ transform.position.y, transform.position.z), transform.position, 1.5f);
                    Invoke("Unfreeze", 2);
                }
                if (other.gameObject.name == "IceFloor" )
                {
                    //other.gameObject.GetComponent<AudioSource>().Play();
                    //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    //gameObject.GetComponent<AudioSource>().PlayOneShot(uppercutted);
                    slippingOnIce = true;
                    other.gameObject.GetComponent<Animator>().Play("IceFloor");
                    canWalk = false;
                    moveX = 1;
                    //health -= 3;
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);

                }
                else if(other.name != "FanRaise")
                {
                    slippingOnIce = false;
                }
                if (other.gameObject.name == "SupermanPush" && target.GetComponent<mkPlayer>().canDamage == true)//&& canDamage == true
                {
                        if (!anim.GetCurrentAnimatorStateInfo(0).IsName(this.name + "DR"))
                        {
                            DamageLevel = 0;
                            health -= 2;
                            other.gameObject.GetComponent<AudioSource>().Play();
                            other.gameObject.GetComponentInChildren<Animator>().Play("Hit");
                        gameObject.GetComponent<AudioSource>().PlayOneShot(roundhoused);
                    }
                        anim.Play(this.name + "DR");
                        
                        canWalk = false;
                        transform.position = target.GetComponent<mkPlayer>().explosionPos.position;
                        //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                        
                        
                        rb.AddExplosionForce(200 / 40, explosionPos.position, 50, 0f, ForceMode.Impulse);

                    //health -= 1;
                    //rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.5f, ForceMode.Impulse);
                    

                }
                ///////////FATALITIES SECTION////////////
                if (other.gameObject.name == "Toasty")//instant burn to death
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    //Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);
                    gameObject.GetComponent<BoxCollider>().isTrigger = false;//set this way for lava pit
                    canWalk = false;
                    moveX = 1;
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    //rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    gameObject.GetComponent<MilkShake.Demo.ShakeButton>().UIShakeOnce();
                    anim.Play("FireSkeleton");
                    DamageLevel = 0;

                }
                if (other.gameObject.name == "Decap")//head pop off
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);

                    canWalk = false;
                    moveX = 1;
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    gameObject.GetComponent<MilkShake.Demo.ShakeButton>().UIShakeOnce();
                    anim.Play(this.name + "Decap");
                    DamageLevel = 0;
                    if(GameObject.Find("Head"))
                        GameObject.Find("Head").GetComponent<SpriteRenderer>().sprite = headSprite;
                    else
                    {
                        Invoke("SpawnHead", 0.01f);
                        
                    }

                }
                if (other.gameObject.name == "DecapOnce")//head pop off
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);

                    canWalk = false;
                    moveX = 1;
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    gameObject.GetComponent<MilkShake.Demo.ShakeButton>().UIShakeOnce();
                    anim.Play(this.name + "Decap");
                    DamageLevel = 0;
                    if (GameObject.Find("Head"))
                        GameObject.Find("Head").GetComponent<SpriteRenderer>().sprite = headSprite;
                    else
                    {
                        Invoke("SpawnHeadOnce", 0.01f);

                    }

                }
                if (other.gameObject.name == "SpineRip")//torso pop off
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);

                    canWalk = false;
                    moveX = 1;
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(20, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    gameObject.GetComponent<MilkShake.Demo.ShakeButton>().UIShakeOnce();
                    anim.Play(this.name + "Torso");
                    DamageLevel = 0;
                    /*if (GameObject.Find("Head"))
                        GameObject.Find("Head").GetComponent<SpriteRenderer>().sprite = headSprite;
                    */
                        Invoke("SpawnLegs", 0.01f);

                }
                if (other.gameObject.name == "SupermanPushTorso")//torso pop off Raiden
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);

                    canWalk = false;
                    moveX = 1;
                    other.gameObject.GetComponent<AudioSource>().Play();
                    other.gameObject.GetComponentInChildren<Animator>().Play("Hit");
                    target.transform.LookAt(transform);
                    //rb.AddExplosionForce(250 / 40, explosionPos.position, 50, 8f, ForceMode.Impulse);
                    rb.AddExplosionForce(50, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    gameObject.GetComponent<MilkShake.Demo.ShakeButton>().UIShakeOnce();
                    anim.Play(this.name + "Torso");
                    DamageLevel = 0;
                    /*if (GameObject.Find("Head"))
                        GameObject.Find("Head").GetComponent<SpriteRenderer>().sprite = headSprite;
                    */
                    Invoke("SpawnLegs", 0.01f);

                }
                if (other.gameObject.name == "SpineDestroy")//Liu Kang dragon bite, subzero ice ball
                {
                    //other.gameObject.GetComponent<AudioSource>().Play();
                    //gameObject.GetComponent<CapsuleCollider>().enabled = false;
                    //gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    //rb.constraints = RigidbodyConstraints.FreezeAll;
                    //Instantiate(acidSplash, new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z), Falling.transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);

                    canWalk = false;
                    moveX = 1;
                    anim.Play("Gone");
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    Instantiate(bloodBig, new Vector3(transform.position.x, transform.position.y, transform.position.z), transform.rotation);
                    Invoke("SpawnLegs", 0.01f);
                    //health -= 3;

                }
                if (other.gameObject.name == "Halved")//Kung laos hat slicer
                {
                    //other.gameObject.GetComponent<AudioSource>().Play();
                    //gameObject.GetComponent<CapsuleCollider>().enabled = false;
                    //gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    //rb.constraints = RigidbodyConstraints.FreezeAll;
                    //Instantiate(acidSplash, new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z), Falling.transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);

                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "Halved");
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    Instantiate(bloodBig, new Vector3(transform.position.x, transform.position.y, transform.position.z), transform.rotation);
                    //health -= 3;

                }
                if(other.gameObject.name == "Paralyze")
                {
                    //gameObject.GetComponent<AudioSource>().PlayOneShot();
                    
                    canWalk = false;
                    moveX = 1;
                    anim.speed = 0.1f;
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    //health -= 3;
                }
                if(other.gameObject.name == "Unparalyze")
                {
                    //gameObject.GetComponent<AudioSource>().PlayOneShot();
                    
                    canWalk = false;
                    moveX = 1;
                    anim.speed = 1;
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    //health -= 3;
                }
                if (other.gameObject.name == "Disappear" )//Reptile Acid fatality
                {
                    //other.gameObject.GetComponent<AudioSource>().Play();
                    //gameObject.GetComponent<CapsuleCollider>().enabled = false;
                    //gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    //rb.constraints = RigidbodyConstraints.FreezeAll;
                    //Instantiate(acidSplash, new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z), Falling.transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);
                    anim.speed = 1f;
                    canWalk = false;
                    moveX = 1;
                    anim.Play("Gone");
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    //health -= 3;

                }
                if (other.gameObject.name == "DisappearLonger")//Raiden Electrocution Fatal
                {
                    //other.gameObject.GetComponent<AudioSource>().Play();
                    //gameObject.GetComponent<CapsuleCollider>().enabled = false;
                    //gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    //rb.constraints = RigidbodyConstraints.FreezeAll;
                    //Instantiate(acidSplash, new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z), Falling.transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);

                    canWalk = false;
                    moveX = 1;
                    anim.Play("Gone");
                    anim.speed = 0.2f;
                    fatalCombo = true;
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    //health -= 3;

                }
                if (other.gameObject.name == "SpinKick" && canDamage == true && jumping == false)
                {
                    fatalCombo = true;
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().Play();
                    anim.Play(this.name + "DChop");
                    //DamageLevel += 1;
                    //health -= 1;
                }
                else if(canDamage == true)
                {
                    fatalCombo = false;
                }
                //////////END OF FATALITIES SECTION///////////
                if ((other.gameObject.name == "Slide") && target.GetComponent<mkPlayer>().canDamage == true)//subzero ice slide
                {
                    //Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    other.gameObject.GetComponent<AudioSource>().Play();
                    gameObject.GetComponent<AudioSource>().PlayOneShot(swept);
                    moveX = 0;
                    target.GetComponent<Rigidbody>().linearVelocity = new Vector3((moveX + Mathf.Abs(moveX * 0.15f) * transform.localScale.x) * speed, target.GetComponent<Rigidbody>().linearVelocity.y, moveZ * speed);
                    canWalk = false;
                    moveX = 1;
                    rb.AddExplosionForce(20 / 30, explosionPos.position, 50, 5f, ForceMode.Impulse);
                    rb.AddExplosionForce(30 / 20, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    anim.Play(this.name + "DRK");
                    DamageLevel = 0;
                    health -= 1;

                }
                if (((other.gameObject.name == "JumpKick") || other.gameObject.name == "FlyKick") && target.GetComponent<mkPlayer>().canDamage == true)//&& canDamage == true
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    if (canDamage == true || other.gameObject.name == "FlyKick")
                    {
                        Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                        
                        gameObject.GetComponent<AudioSource>().PlayOneShot(roundhoused);
                        moveX = 0;
                        
                        health -= 1;
                    }
                    target.GetComponent<Rigidbody>().linearVelocity = new Vector3((moveX + Mathf.Abs(moveX * 0.15f) * transform.localScale.x) * speed, target.GetComponent<Rigidbody>().linearVelocity.y, moveZ * speed);
                    canWalk = false;
                    moveX = 1;
                    if (target.GetComponent<mkPlayer>().jumping != true && other.gameObject.name == "JumpKick")//kneed the opponent so less force
                    {
                        rb.AddExplosionForce(20 / 30, explosionPos.position, 50, 5f, ForceMode.Impulse);
                        rb.AddExplosionForce(30 / 20, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    }
                    else
                    {
                        rb.AddExplosionForce(50 / 30, explosionPos.position, 50, 5f, ForceMode.Impulse);
                        rb.AddExplosionForce(60 / 20, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    }

                    anim.Play(this.name + "DRK");
                    DamageLevel = 0;
                    

                }
            if (((other.gameObject.name == "RoundhouseKick" && canDamage == true) || ((other.gameObject.name == "HighKick" || other.gameObject.name == "LowKick" || other.gameObject.name == "LowPunch" || other.gameObject.name == "HighPunchP1") && canDamage == true && jumping == true)) && target.GetComponent<mkPlayer>().canDamage == true)
            {
                other.gameObject.GetComponent<AudioSource>().Play();
                if((other.gameObject.name == "HighKick" || other.gameObject.name == "LowKick" || other.gameObject.name == "LowPunch" || other.gameObject.name == "HighPunchP1"))
                    {
                        Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    }
                    else
                    {
                        Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    }
                gameObject.GetComponent<AudioSource>().PlayOneShot(roundhoused);

                canWalk = false;
                moveX = 1;
                if(jumping == false) //round house kick
                    {
                        //rb.AddExplosionForce(50, explosionPos.position, 50, 5f, ForceMode.Impulse);
                        //rb.AddExplosionForce(200, explosionPos.position, 100, 0.01f, ForceMode.Impulse);
                        rb.AddExplosionForce(100 / 30, explosionPos.position, 50, 5f, ForceMode.Impulse);
                        rb.AddExplosionForce(120 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                        health -= 3;
                    }
                 else
                    {
                        rb.AddExplosionForce(90 / 30, explosionPos.position, 50, 5f, ForceMode.Impulse);
                        rb.AddExplosionForce(100 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                        if (other.gameObject.name == "HighKick" || other.gameObject.name == "LowKick")
                        {
                            health -= 2;
                        }
                    }
                    
                anim.Play(this.name + "DRK");
                DamageLevel = 0;
                    noJumpCHeck = true;
                    

                }
                
                if (other.gameObject.name == "HighKick" && canDamage == true && jumping == false && target.GetComponent<mkPlayer>().canDamage == true)
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().Play();

                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DR");
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    //health -= 3;

                }
                if (other.gameObject.name == "Spikes")
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().Play();
                    
                    
                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DD");
                    rb.linearVelocity = new Vector3(0, 1, rb.linearVelocity.z);
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    if (doneFor)//anim.GetInteger("Dead") == 0 && 
                    {
                        //rb.constraints = RigidbodyConstraints.FreezeAll;
                        rb.useGravity = false;
                        rb.linearVelocity = new Vector3(0, 1, rb.linearVelocity.z);
                        gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);
                        finished = true;
                    }
                    DamageLevel = 0;
                    health -= 2;

                }
                
                if (other.gameObject.name == "BikeKick" && target.GetComponent<mkPlayer>().canDamage == true)
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().Play();
                    rb.AddExplosionForce(75 / 30, explosionPos.position, 50, 0.5f, ForceMode.Impulse);
                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DR");
                    rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;
                    health -= 1;

                }

                if (other.gameObject.name == "Blade" && target.GetComponent<mkPlayer>().canDamage == true)//&& canDamage == true && jumping == false
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.35f, transform.position.z), transform.rotation);
                    Instantiate(bloodSplatterLight, new Vector3(transform.position.x, transform.position.y + 0.4f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(roundhoused);

                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DR");
                    rb.AddExplosionForce(200, explosionPos.position, 50, 0.01f);
                    DamageLevel = 0;
                    health -= 3;

                }
                if (other.gameObject.name == "LegGrab" )
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    gameObject.GetComponent<AudioSource>().PlayOneShot(roundhoused);
                    rb.AddExplosionForce(100 / 30, explosionPos.position, 50, 5f, ForceMode.Impulse);
                    rb.AddExplosionForce(120 / 30, explosionPos.position, 50, 0.01f, ForceMode.Impulse);
                    health -= 3;
                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DRK");
                    //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
                    DamageLevel = 0;


                }
                if (other.gameObject.name == "Choppers" && canDamage == true && jumping == false && target.GetComponent<mkPlayer>().canDamage == true)
                {
                    other.gameObject.GetComponent<AudioSource>().Play();
                    Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.35f, transform.position.z), transform.rotation);
                    Instantiate(bloodSplatterLight, new Vector3(transform.position.x, transform.position.y + 0.4f, transform.position.z), transform.rotation);
                    Instantiate(bloodBig, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
                    gameObject.GetComponent<AudioSource>().PlayOneShot(roundhoused);

                    canWalk = false;
                    moveX = 1;
                    anim.Play(this.name + "DChop");
                    rb.AddExplosionForce(50, explosionPos.position, 50, 0.01f);
                    DamageLevel = 0;
                    health -= 5;

                }
                if ((other.gameObject.name == "LowKick" && canDamage == true && jumping == false && target.GetComponent<mkPlayer>().canDamage == true)|| other.gameObject.name == "GroundSlam")
            {
                other.gameObject.GetComponent<AudioSource>().Play();
                gameObject.GetComponent<AudioSource>().Play();

                canWalk = false;
                moveX = 1;
                anim.Play(this.name + "DR");
                rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f);
                DamageLevel = 0;
                health -= 3;

            }
            if (other.gameObject.name == "SweepKick" && canDamage == true && target.GetComponent<mkPlayer>().canDamage == true)
            {
                other.gameObject.GetComponent<AudioSource>().Play();
                gameObject.GetComponent<AudioSource>().PlayOneShot(swept);

                canWalk = false;
                moveX = 1;
                anim.Play(this.name + "DS");
                //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f);
                DamageLevel = 0;
                health -= 2;

            }
            if (other.gameObject.name == "Spear" && target.GetComponent<mkPlayer>().canDamage == true)//&& canDamage == true
                {
                    lastAnim = (this.name + "DSpear");
                    noJumpCHeck = true;
                    canWalk = false;
                    other.gameObject.GetComponent<AudioSource>().Play();
                Instantiate(bloodSplatterLight, new Vector3(transform.position.x, transform.position.y, transform.position.z), transform.rotation);
                gameObject.GetComponent<AudioSource>().PlayOneShot(getOverHere);

                
               // moveX = 1;

                rb.AddExplosionForce(-50, explosionPos.position, 50, 10f);
                anim.Play(this.name + "DSpear");
                DamageLevel = 0;
                health -= 3;
                

            }
            }
            //justHit = false;
        }
       
        healthBar.value = health / MaxHealth;
        //justHit = false;
    }
    void fallOffPit()
    {
        anim.Play(this.name + "DFB");
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.AddForce(new Vector3(0, 25, 25));
        gameObject.GetComponent<BoxCollider>().isTrigger = true;
    }
    void SpawnHead()
    {
        newHead = Instantiate(rollingHead, explosionPos.position, explosionPos.rotation);
        newHead.transform.localScale = transform.localScale;
        newHead.GetComponent<SpriteRenderer>().sprite = headSprite;
        newHead.GetComponent<Rigidbody>().AddExplosionForce(1, explosionPos.position, 2, 5f, ForceMode.Impulse);
        newHead.GetComponent<Rigidbody>().AddTorque(Vector3.up * 5);
    }
    void SpawnHeadOnce()
    {
        if (newHead == null)
        {
            newHead = Instantiate(rollingHead, explosionPos.position, explosionPos.rotation);
            newHead.transform.localScale = transform.localScale;
            newHead.GetComponent<SpriteRenderer>().sprite = headSprite;
            newHead.GetComponent<Rigidbody>().AddExplosionForce(1, explosionPos.position, 2, 5f, ForceMode.Impulse);
            newHead.GetComponent<Rigidbody>().AddTorque(Vector3.up * 5);
        }
        else
        {

        }
    }
    void SpawnLegs()
    {
        if(newLegs == null)
        {
            newLegs = Instantiate(legs, new Vector3(explosionPos.position.x, explosionPos.position.y, transform.position.z), explosionPos.rotation);
            newLegs.transform.localScale = transform.localScale;
            //newLegs.transform.rotation = new Quaternion(newLegs.transform.rotation.x, newLegs.transform.rotation.y, -10.736f * transform.localScale.x, newLegs.transform.rotation.w);
            newLegs.GetComponent<SpriteRenderer>().sprite = torsoSprite;
            //newLegs.GetComponent<Rigidbody>().AddExplosionForce(-1.3f, newLegs.transform.position, 2, 0f, ForceMode.Impulse);
        }
        else
        {
            Instantiate(bloodSlash, transform.position, transform.rotation);
            //newLegs.GetComponent<Rigidbody>().AddExplosionForce(-0.7f, newLegs.transform.position, 2, 0f, ForceMode.Impulse);
        }
        
        //newHead.GetComponent<Rigidbody>().AddTorque(Vector3.up * 5);
    }
   private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name == "FallDamage" && gameObject.GetComponent<SpriteRenderer>().enabled == true)//I've FALLEN AND Can't Get UP
        {
            //other.gameObject.GetComponent<AudioSource>().Play();
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            GameObject fallDeath = Instantiate(Falling, transform.position, Falling.transform.rotation);
            //gameObject.GetComponent<AudioSource>().Play();
            fallingDeath fd = fallDeath.GetComponent<fallingDeath>();
            rb.constraints = RigidbodyConstraints.FreezeAll;
            transform.position = startingPos;
            fd.female = female;
            fd.FallingClips = FallingClips;
            fd.formerSelf = this;
            health = 0;
            canWalk = false;
            moveX = 1;
            health -= 1;
            anim.Play(this.name + "DD");
            //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
            DamageLevel = 0;
            //health -= 3;

        }//Pool Of Acid
        if (other.gameObject.name == "Pool Of Acid" && gameObject.GetComponent<SpriteRenderer>().enabled == true)//I've FALLEN AND Can't Get UP
        {
            //other.gameObject.GetComponent<AudioSource>().Play();
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            Instantiate(acidSplash, new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z), transform.rotation);
            gameObject.GetComponent<AudioSource>().PlayOneShot(screaming);
            health = 0;
            canWalk = false;
            moveX = 1;
            health -= 1;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            anim.Play(this.name + "DD");
            //rb.AddExplosionForce(100, explosionPos.position, 50, 0.01f, ForceMode.Force);
            DamageLevel = 0;
            //health -= 3;

        }
        if(other.gameObject.name == "IceFloor")
        {
            rb.AddExplosionForce(-0.1f, explosionPos.position, 50, 0.01f, ForceMode.VelocityChange);
            slippingOnIce = true;
            canDamage = true;
            anim.Play(this.name + "DR");
            DamageLevel = 0;
        }
        if (other.gameObject.name == "FanRaise")
        {
            slippingOnIce = true;
            canWalk = false;
            canDamage = true;
            anim.Play(this.name + "DR");
            rb.useGravity = false;
            health -= 1;
            rb.AddForce(new Vector3(-0.004f * transform.localScale.x, 0.008f, 0));
        }
            if (other.gameObject.name == "HighKick" && canDamage == true && jumping == false && target.GetComponent<mkPlayer>().canDamage == true && blocking == false)
        {
            other.gameObject.GetComponent<AudioSource>().Play();
            Instantiate(bloodSplatterLight, new Vector3(transform.position.x + 0.1f, transform.position.y + 0.45f, transform.position.z), transform.rotation);
            gameObject.GetComponent<AudioSource>().Play();

            canWalk = false;
            moveX = 1;
            anim.Play(this.name + "DR");
            rb.AddExplosionForce(200, explosionPos.position, 50, 0.01f, ForceMode.Force);
            DamageLevel = 0;
            health -= 3;

        }
        if (other.gameObject.name == "Spear" && target.GetComponent<mkPlayer>().canDamage == true && blocking == false)//&& canDamage == true
        {
            lastAnim = (this.name + "DSpear");
            anim.Play(this.name + "DSpear");
            if(canPunch)
                Instantiate(bloodSplatterLight, new Vector3(transform.position.x, transform.position.y, transform.position.z), transform.rotation);
            canWalk = false;
            canPunch = false;
            /* noJumpCHeck = true;
             canWalk = false;
             other.gameObject.GetComponent<AudioSource>().Play();
             Instantiate(bloodSplatterLight, new Vector3(transform.position.x, transform.position.y, transform.position.z), transform.rotation);
             gameObject.GetComponent<AudioSource>().PlayOneShot(getOverHere);


             // moveX = 1;

             rb.AddExplosionForce(-50, explosionPos.position, 50, 10f);
             anim.Play(this.name + "DSpear");
             DamageLevel = 0;
             health -= 3;
            */


        }
        healthBar.value = health / MaxHealth;
    }
    public void Unfreeze()
    {
        gameObject.GetComponent<SpriteRenderer>().material.color = Color.white;
        //gameObject.GetComponent<SpriteRenderer>().material.SetColor("_Color", Color.white);
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        anim.enabled = true;
    }
    public void GrabAttack(string successAnim)
    {
        if(Vector3.Distance(transform.position, target.transform.position) < 0.75f)
        {
            if (doneFor)
            {
                finished = true;
            }
            if(successAnim == "")
            {
                throwedGuySeen = false;
            }
            else
            {
                anim.Play(successAnim);
            }
            
        }
    }
    void endRound()//we win!
    {
        Camera.main.GetComponent<fightingCamera>().endRound = true;
        GameObject WinText = GameObject.Find(name + "Wins");
        WinText.transform.GetChild(0).gameObject.SetActive(true);
        //wonBattle = true;
    }
}
