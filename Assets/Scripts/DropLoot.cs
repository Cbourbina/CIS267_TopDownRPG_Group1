using NUnit.Framework;
using System;
using Unity.VisualScripting;
using UnityEngine;

public class DropLoot : MonoBehaviour
{
    [SerializeField]
    private GameObject weaponPrefabToDrop;
    [SerializeField]
    private GameObject lightOrbPrefabToDrop;
    [SerializeField]
    private GameObject heartFragment;
    [SerializeField]
    private GameObject greenCrystal;
    [SerializeField]
    private GameObject purpleCrystal;
    [SerializeField]
    private GameObject goldCrystal;
    private int randomNum;
    [SerializeField]
    private float itemDropRadius = 5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        randomNum = UnityEngine.Random.Range(0, 100);
    }

    public void dropLoot()
    {
        Vector2 randomOffset;
        Vector3 spawnPosition;

        if (weaponPrefabToDrop != null)
        {
            if (randomNum <= 30)
            {
                //Offsets items dropped so they wont be right on top of the light orb
                randomOffset = UnityEngine.Random.insideUnitCircle * itemDropRadius;
                spawnPosition = transform.position + (Vector3)randomOffset;

                Instantiate(weaponPrefabToDrop, spawnPosition, Quaternion.identity);
            }
            else if (randomNum <= 40)
            {
                randomOffset = UnityEngine.Random.insideUnitCircle * itemDropRadius;
                spawnPosition = transform.position + (Vector3)randomOffset;

                Instantiate(purpleCrystal, spawnPosition, Quaternion.identity);
            }
            else if (randomNum <= 50)
            {
                randomOffset = UnityEngine.Random.insideUnitCircle * itemDropRadius;
                spawnPosition = transform.position + (Vector3)randomOffset;

                Instantiate(goldCrystal, spawnPosition, Quaternion.identity);
            }
            else if (randomNum <= 60)
            {
                randomOffset = UnityEngine.Random.insideUnitCircle * itemDropRadius;
                spawnPosition = transform.position + (Vector3)randomOffset;

                Instantiate(greenCrystal, spawnPosition, Quaternion.identity);
            }
            else
            {
                randomOffset = UnityEngine.Random.insideUnitCircle * itemDropRadius;
                spawnPosition = transform.position + (Vector3)randomOffset;

                Instantiate(heartFragment, spawnPosition, Quaternion.identity);
            }
        }
        if (lightOrbPrefabToDrop != null)
        {
            randomOffset = UnityEngine.Random.insideUnitCircle * itemDropRadius;
            spawnPosition = transform.position + (Vector3)randomOffset;

            Instantiate(lightOrbPrefabToDrop, spawnPosition, Quaternion.identity);
        }

    }
}
