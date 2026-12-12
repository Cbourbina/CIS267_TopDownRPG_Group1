using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public Sprite icon;
    public GameObject prefab;

    //Weapon Stats
    public int damage = 10;
    public float cooldown = 0.5f;
    public float hitboxDuration = 0.25f;
}
