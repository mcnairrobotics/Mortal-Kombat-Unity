using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
public class directionSpeaker : MonoBehaviour
{
    public int PN;
    private float moveX;
    private float moveY;
    private float LastMoveX;
    private float LastMoveY;
    private specialMovesScript sp;
    public SpecialMovesList[] specialMoves = new SpecialMovesList[1];
    public SpecialMovesList[] fatalitys = new SpecialMovesList[1];
    private Animator anim;
    public Transform fireballPosition;
    public float moveTimer;
    private int lastSP = 0;
    public bool fatalitiesEnabled;
    private bool fatalityCheck;
    private Rigidbody rb;
    private string currentAnim;
    public float zStart;
    // Start is called before the first frame update
    void Start()
    {
        zStart = transform.position.z;
        sp = GameObject.Find("Special Moves").GetComponent<specialMovesScript>();
        anim = gameObject.GetComponent<Animator>();
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
            
        if(fatalitiesEnabled)
        {
            
            SpecialMovesList[] combinedArray = new SpecialMovesList[specialMoves.Length + fatalitys.Length];
            for (int i = 0; i < fatalitys.Length; i++)
                combinedArray[i] = fatalitys[i];
            for (int i = 0; i < specialMoves.Length; i++)
                combinedArray[i + fatalitys.Length] = specialMoves[i];
           
            specialMoves = combinedArray;
            fatalityCheck = true;
            fatalitiesEnabled = false;
        }
        moveX = Input.GetAxisRaw("Horizontal" + PN) * transform.localScale.x;
        if (PN == 2)
            moveX = Mathf.RoundToInt(moveX);
        moveY = Input.GetAxisRaw("Vertical" + PN);
        if (PN == 2)
            moveY = Mathf.RoundToInt(moveY);
        if (moveX != 0 && moveX != LastMoveX)
        {
            sp.detectDirection(moveX, PN, false);
            LastMoveX = moveX;
        }
        else
        {
            //so that player can hit same direction multiple times
            LastMoveX = moveX;
        }
        if (moveY != 0 && moveY != LastMoveY)
        {
            sp.detectDirection(moveY, PN, true);
            LastMoveY = moveY;
        }
        else
        {
            //so that player can hit same direction multiple times
            LastMoveY = moveY;
        }
        if (moveTimer > specialMoves[lastSP].Cooldown && gameObject.GetComponent<mkPlayer>().canDamage == true)
        {
            if (PN == 1)
            {
                for (int s = 0; s < specialMoves.Length; s++)//goes through each special move s on the list of special moves for char
                {
                    if(specialMoves[s].jumpAttack == gameObject.GetComponent<mkPlayer>().jumping || (specialMoves[s].jumpAttack == true && gameObject.GetComponent<mkPlayer>().canWalk) || (fatalitiesEnabled))
                    {
                        int moveCheck = specialMoves[s].InputSequence.Length - 1;
                        //print(moveCheck);
                        int correctNum = -1;

                        for (int k = sp.p1Add; k > 0; k--)
                        {
                            if (moveCheck != correctNum && GetComponent<BoxCollider>().center.y < -0.01f)
                                if (sp.player1Input[k] == specialMoves[s].InputSequence[moveCheck] || ((sp.player1Input[k].Length == 3 && specialMoves[s].InputSequence[moveCheck].Length == 3) && int.Parse(sp.player1Input[k].Substring(2)) > int.Parse(specialMoves[s].InputSequence[moveCheck].Substring(2))))
                            {
                                //print(correctNum);
                                //correctNum += 1;
                                if (fatalityCheck)//check if too far for fatality. If so, reset the move check
                                {
                                        gameObject.GetComponent<mkPlayer>().fatalitiesEnabled = true;
                                    for (int m = 0; m < fatalitys.Length; m++)
                                    {
                                        if (specialMoves[s].Animation == fatalitys[m].Animation)
                                        {
                                            if (Vector3.Distance(transform.position, gameObject.GetComponent<mkPlayer>().target.transform.position) > 0.8f && specialMoves[s].jumpAttack != true)
                                            {
                                                moveCheck = specialMoves[s].InputSequence.Length - 1;
                                            }

                                        }
                                    }
                                }
                                moveCheck -= 1;
                                if (moveCheck == correctNum)//move done successfully
                                {
                                    
                                    print(specialMoves[s].Animation);
                                        if (fatalityCheck)
                                        {
                                            for (int m = 0; m < fatalitys.Length; m++)
                                            {
                                                if(specialMoves[s].Animation == fatalitys[m].Animation)
                                                {
                                                    //if fatalities are enabled and played a fatality from fatality list . . .
                                                    fightingCamera fc = Camera.main.GetComponent<fightingCamera>();
                                                    fc.playFatality = true;
                                                    if (specialMoves[s].Type == 21)//babality
                                                        fc.fatalType = 1;
                                                    if (specialMoves[s].Type == 22)//friendship
                                                        fc.fatalType = 2;
                                                }
                                            }
                                                
                                        }
                                    if(specialMoves[s].Type == 7)//mileena tele-punch
                                    {
                                        Transform camTransform = GameObject.Find("Camera").transform;
                                        transform.position = new Vector3(camTransform.position.x, camTransform.position.y + 1, transform.position.z);
                                        
                                        //flip sprite code 
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x < transform.position.x)
                                        { // face left
                                            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

                                        }
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x >= transform.position.x)
                                        { // face right
                                            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                                        }
                                        rb.linearVelocity = new Vector3((3.35f * transform.localScale.x) * gameObject.GetComponent<mkPlayer>().speed, rb.linearVelocity.y, rb.linearVelocity.z);
                                    }
                                    else if(specialMoves[s].Type == 5)//scorpion tele-punch
                                    {
                                        transform.position = GameObject.Find("teleH" + transform.localScale.x).transform.position;
                                        
                                        //flip sprite code 
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x < transform.position.x)
                                        { // face left
                                            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

                                        }
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x >= transform.position.x)
                                        { // face right
                                            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                                        }
                                        rb.linearVelocity = new Vector3((3.35f * transform.localScale.x) * gameObject.GetComponent<mkPlayer>().speed, rb.linearVelocity.y, rb.linearVelocity.z);
                                    }
                                    else if (specialMoves[s].Type == 4)
                                        {
                                            transform.position = GameObject.Find("tele" + transform.localScale.x).transform.position;

                                            //flip sprite code 
                                            if (gameObject.GetComponent<mkPlayer>().target.transform.position.x < transform.position.x)
                                            { // face left
                                                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

                                            }
                                            if (gameObject.GetComponent<mkPlayer>().target.transform.position.x >= transform.position.x)
                                            { // face right
                                                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                                            }
                                            if(name != "Raiden")
                                            {
                                                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 2f, rb.linearVelocity.z);
                                            }
                                            else
                                            {
                                                rb.linearVelocity = new Vector3(rb.linearVelocity.x, -2f, rb.linearVelocity.z);
                                            }
                                            //rb.velocity = new Vector3((3.35f * transform.localScale.x) * gameObject.GetComponent<mkPlayer>().speed, rb.velocity.y, rb.velocity.z);
                                        }
                                        else if(specialMoves[s].Type == 1 && specialMoves[s].jumpAttack == true)//air fireball
                                    {
                                        gameObject.GetComponent<mkPlayer>().moveX = 0; 
                                        rb.linearVelocity = new Vector3(0, 0.01f, rb.linearVelocity.z);
                                        //gameObject.GetComponent<Rigidbody>().AddForce(transform.up * -100 * gameObject.GetComponent<Rigidbody>().velocity.y);//balances out gravity with an equal but opposite force
                                    }
                                    anim.Play(specialMoves[s].Animation);
                                    currentAnim = specialMoves[s].Animation;
                                    sp.p1Add = 0;
                                    lastSP = s;
                                    moveTimer = 0;
                                    Invoke("playSpecialMove", 0.1f);
                                }
                                else
                                {
                                    //k++;
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    
                }
            }

            if (PN == 2)
            {
                for (int s = 0; s < specialMoves.Length; s++)
                {
                    if (specialMoves[s].jumpAttack == gameObject.GetComponent<mkPlayer>().jumping || (specialMoves[s].jumpAttack == true && gameObject.GetComponent<mkPlayer>().canWalk))
                    {
                        int moveCheck = specialMoves[s].InputSequence.Length - 1;
                        //print(moveCheck);
                        int correctNum = -1;

                        for (int k = sp.p2Add; k > 0; k--)
                        {

                            if (sp.player2Input[k] == specialMoves[s].InputSequence[moveCheck] || ((sp.player2Input[k].Length == 3 && specialMoves[s].InputSequence[moveCheck].Length == 3) && int.Parse(sp.player2Input[k].Substring(2)) > int.Parse(specialMoves[s].InputSequence[moveCheck].Substring(2))))
                            {
                                //print(correctNum);
                                //correctNum += 1;
                                moveCheck -= 1;
                                if (moveCheck == correctNum)
                                {
                                    print(specialMoves[s].Animation);

                                    if (specialMoves[s].Type == 7)
                                    {
                                        Transform camTransform = GameObject.Find("Camera").transform;
                                        transform.position = new Vector3(camTransform.position.x, camTransform.position.y + 1, transform.position.z);
      
                                        //flip sprite code 
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x < transform.position.x)
                                        { // face left
                                            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

                                        }
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x >= transform.position.x)
                                        { // face right
                                            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                                        }
                                        rb.linearVelocity = new Vector3((3.35f * transform.localScale.x) * gameObject.GetComponent<mkPlayer>().speed, rb.linearVelocity.y, rb.linearVelocity.z);
                                    }else if (specialMoves[s].Type == 5)
                                    {
                                        transform.position = GameObject.Find("teleH" + transform.localScale.x).transform.position;
                                                                          
                                        //flip sprite code 
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x < transform.position.x)
                                        { // face left
                                            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

                                        }
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x >= transform.position.x)
                                        { // face right
                                            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                                        }
                                        rb.linearVelocity = new Vector3((3.35f * transform.localScale.x) * gameObject.GetComponent<mkPlayer>().speed, rb.linearVelocity.y, rb.linearVelocity.z);
                                    }
                                    else if (specialMoves[s].Type == 4)
                                    {
                                        
                                        Vector3 targetPos = GameObject.Find("tele" + transform.localScale.x).transform.position;
                                        rb.linearVelocity = new Vector3((3.35f * transform.localScale.x) * gameObject.GetComponent<mkPlayer>().speed, rb.linearVelocity.y, 0);
                                        transform.position = new Vector3(targetPos.x, targetPos.y, zStart);
                                        
                                        //flip sprite code 
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x < transform.position.x)
                                        { // face left
                                            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

                                        }
                                        if (gameObject.GetComponent<mkPlayer>().target.transform.position.x >= transform.position.x)
                                        { // face right
                                            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                                        }
                                        
                                    }
                                    else if (specialMoves[s].Type == 1 && specialMoves[s].jumpAttack == true)//air fireball
                                    {
                                        gameObject.GetComponent<mkPlayer>().moveX = 0;
                                        rb.linearVelocity = new Vector3(0, 1, rb.linearVelocity.z);
                                        //gameObject.GetComponent<Rigidbody>().AddForce(transform.up * -100 * gameObject.GetComponent<Rigidbody>().velocity.y);//balances out gravity with an equal but opposite force
                                    }
                                    anim.Play(specialMoves[s].Animation);
                                    currentAnim = specialMoves[s].Animation;
                                    sp.p2Add = 0;
                                    lastSP = s;
                                    moveTimer = 0;
                                    Invoke("playSpecialMove", 0.1f);
                                }
                                else
                                {
                                    //k++;
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }

        }
        else
        {
            moveTimer += Time.deltaTime;
        }
        

    }
    void playSpecialMove()
    {
        if(gameObject.GetComponent<mkPlayer>().canDamage == true && !anim.GetCurrentAnimatorStateInfo(0).IsName(currentAnim))
        {
            anim.Play(currentAnim);
        }
        //print("wtf!!");
        Invoke("correctZPos", 0.1f);
    }
    
    void correctZPos()
    {
        //print("wtf!!");
        transform.position = new Vector3(transform.position.x, transform.position.y, zStart);
    }
    public void SpecialMoveSpecial(int index)
    {
        /*if(specialMoves[index].Type == 1)
        {
            Instantiate(fireball, fireballPosition.position, fireballPosition.rotation);
        }
        */
    }
    public void SpecialMoveFireball(GameObject fireball)
    {
         GameObject fireballTemp = Instantiate(fireball, fireballPosition.position, fireballPosition.rotation, fireballPosition);
        fireballTemp.GetComponentInChildren<Projectile>().PN = PN;
    }
    public void SpecialMoveFlyingAttack(float verticalOffset)
    {
        //gameObject.GetComponent<Rigidbody>().useGravity = false;
        if (verticalOffset == 25)
        {

        }
        else if (verticalOffset == 100)//straight up
        {
            gameObject.GetComponent<Rigidbody>().AddForce(transform.up * 1000);
        }
        else
        {
            gameObject.GetComponent<Rigidbody>().AddForce(transform.up * 100 + (transform.up * 100 * verticalOffset));
            gameObject.GetComponent<Rigidbody>().AddForce(transform.right * 1000 * transform.localScale.x);
        }
       
        //Instantiate(fireball, fireballPosition.position, fireballPosition.rotation, fireballPosition);
    }
    public void SpecialMoveInvisible(GameObject smokeEffect)
    {
        GameObject fireballTemp = Instantiate(smokeEffect, fireballPosition.position, fireballPosition.rotation);
        SpriteRenderer sprite = gameObject.GetComponent<SpriteRenderer>();
        sprite.enabled = false;
        //fireballTemp.GetComponentInChildren<Projectile>().PN = PN;
    }
}
