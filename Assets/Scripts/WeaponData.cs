using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
//WeaponData inherits from ItemDatas so weapons can be stored in inventory array along with generic items
public class WeaponData : ItemData
{
    //This script holds weapon stats
    public int damage = 10;
    public float cooldown = 0.5f;
    public float hitboxDuration = 0.25f;
    public int maxDurability = 0;

    public AudioClip attackSound;
    public float volume = 1f;
}
