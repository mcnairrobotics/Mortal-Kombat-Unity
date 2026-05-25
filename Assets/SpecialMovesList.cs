using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpecialMove", menuName = "ScriptableObjects/SpecialMoveList", order = 1)]
public class SpecialMovesList : ScriptableObject
{
    public string Animation;
    public string[] InputSequence;
    [Tooltip("0 nothing (special melee attacks), 1 projectile, 2 flying attack, 3 grab attack, 4 teleport,  5 teleport attack, 6 reptile invisible")]
    public float Type;//0 nothing(special melee attacks), 1 projectile, 2 flying attack, 3 grab attack, 4 teleport,  5 teleport attack, 6 reptile invisible
    public float Cooldown;
    public bool jumpAttack;
}