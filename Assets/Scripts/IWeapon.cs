using UnityEngine;

public interface IWeapon
{
    //This allows enemies to call this function from either the melee or the ranged script
    void tryAttack();
}
