using System;
using UnityEngine;
 
[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    //This script holds all the generic data that all items including weapons use
    public string itemName;
    public Sprite icon;
    public GameObject prefab;
    public bool canStack = false;
}
