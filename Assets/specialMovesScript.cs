using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class specialMovesScript : MonoBehaviour
{
    public string move1X;
    public float move1y;
    public float move2x;
    public float move2y;
    public string[] player1Input = new string[10];
    public string[] player2Input = new string[10];
    public string[] globalInput = new string[10];
    private string[] player1Buttons = { "HP1", "LP1", "LK1", "HK1", "BL1", "R1" };
    private string[] player2Buttons = { "HP2", "LP2", "LK2", "HK2", "BL2", "R2" };
    public int gbAdd = 0;
    public int timeDelay;
    public int p1Add = 0;
    public int p2Add = 0;
    private float moveTimer1;
    private float moveTimer2;
    int i = 0;
    private string heldAttack;
    private string heldAttack2;
    public float moveTimerHid1;
    private float moveTimerHid2;
    // Start is called before the first frame update
    void Start()
    { //sets first input
        globalInput[0] = "";
    }

    // Update is called once per frame
    void Update()
    {
        detectPressedKeyOrButton();
        if (moveTimer1 > 0.3f && player1Input[1] != "")
        {
            p1Add = 0;
            player1Input[1] = "";
            moveTimer1 = 0;
        }
        else 
        {
            moveTimer1 += Time.deltaTime;
        }
        if (moveTimer2 > 0.3f && player2Input[1] != "")
        {
            p2Add = 0;
            player2Input[1] = "";
            moveTimer2 = 0;
        }
        else
        {
            moveTimer2 += Time.deltaTime;
        }
        if (moveTimer1 > 0.01f && moveTimer2 > 0.01f )
        {
            gbAdd = 0;
            globalInput[0] = "";

        }

    }
    public void detectDirection(float moveDirection, int PN, bool vertical)
    {
        string direction = "";
        if(vertical == true)
        {
            //print(moveDirection);
            if(moveDirection > 0)
            {
                direction = "U";
            }
            if (moveDirection < 0)
            {
                direction = "D";
            }
        }
        else
        {
            if (moveDirection > 0)
            {
                direction = "F";
            }
            if (moveDirection < 0)
            {
                direction = "B";
            }
        }
        if (PN == 1)
        {
            p1Add += 1;
            if (p1Add > player1Input.Length - 1)
            {
                p1Add -= 1;
                for (int k = 1; k < player1Input.Length; k++)
                {
                    player1Input[k - 1] = player1Input[k];
                }
            }
            player1Input[p1Add] = direction;
            moveTimer1 = 0;
        }
        if (PN == 2)
        {
            p2Add += 1;
            if (p2Add > player2Input.Length - 1)
            {
                p2Add -= 1;
                for (int k = 1; k < player2Input.Length; k++)
                {
                    player2Input[k - 1] = player2Input[k];
                }
            }
            player2Input[p2Add] = direction;
            moveTimer2 = 0;
        }

    }
    public void detectPressedKeyOrButton()
    {
        string tempStringP1 = "";
        foreach (string attack in player1Buttons)
        {
            if (Input.GetButtonDown(attack))
            {
                tempStringP1 += attack.Substring(0, attack.Length - 1);
                moveTimerHid1 += Time.deltaTime;
                heldAttack = attack;
            } 
            if(Input.GetButton(attack))
            {
                moveTimerHid1 += Time.deltaTime;
                heldAttack = attack;
            }
            if (Input.GetButtonUp(attack) && (Mathf.Round(moveTimer1) > 1f || Mathf.Round(moveTimerHid1) > 1f) && attack == heldAttack)
            {
                tempStringP1 += attack.Substring(0, attack.Length - 1)+Mathf.Round(moveTimerHid1);
                moveTimerHid1 = 0;
            }

        }
        if(tempStringP1 != "")
        {
            moveTimer1 = 0;
            p1Add += 1;
            if (p1Add > player1Input.Length - 1)
            {
                p1Add -= 1;
                for (int k = 1; k < player1Input.Length; k++)
                {
                    player1Input[k - 1] = player1Input[k];
                }
            }
            player1Input[p1Add] = tempStringP1;
            globalInput[gbAdd] = "1";
            gbAdd += 1;
            if (gbAdd > globalInput.Length - 1)
            {
                gbAdd -= 1;
                for (int k = 1; k < globalInput.Length; k++)
                {
                    globalInput[k - 1] = globalInput[k];
                }
            }
        }
            
        //player2
        string tempStringP2 = "";
        foreach (string attack2 in player2Buttons)
        {
            if (Input.GetButtonDown(attack2))
            {
                tempStringP2 += attack2.Substring(0, attack2.Length - 1);
                moveTimerHid2 += Time.deltaTime;
                heldAttack2 = attack2;
            }
            if (Input.GetButton(attack2))
            {
                moveTimerHid2 += Time.deltaTime;
                heldAttack2 = attack2;
            }
            if (Input.GetButtonUp(attack2) && (Mathf.Round(moveTimer2) >= 1f || Mathf.Round(moveTimerHid2) >= 1f) && attack2 == heldAttack2)
            {
                tempStringP2 += attack2.Substring(0, attack2.Length - 1) + Mathf.Round(moveTimerHid2);
                moveTimerHid2 = 0;
            }
        }
        if (tempStringP2 != "")
        {
            //print(attack2);
            moveTimer2 = 0;
            p2Add += 1;
            if (p2Add > player2Input.Length - 1)
            {
                p2Add -= 1;
                for (int k = 1; k < player2Input.Length; k++)
                {
                    player2Input[k - 1] = player2Input[k];
                }
            }
            player2Input[p2Add] = tempStringP2;

            globalInput[gbAdd] = "2";
            gbAdd += 1;
            if (gbAdd > globalInput.Length - 1)
            {
                gbAdd -= 1;
                for (int k = 1; k < globalInput.Length; k++)
                {
                    globalInput[k - 1] = globalInput[k];
                }
            }
        }
    }
    public void detectPressedKeyOrButton(int PN)//CPU
    {
        globalInput[gbAdd] = PN.ToString();
        gbAdd += 1;
        if (gbAdd > globalInput.Length - 1)
        {
            gbAdd -= 1;
            for (int k = 1; k < globalInput.Length; k++)
            {
                globalInput[k - 1] = globalInput[k];
            }
        }
    }
}


