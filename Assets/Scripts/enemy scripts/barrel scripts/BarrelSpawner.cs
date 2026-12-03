using UnityEngine;
using System.Collections;
using System;

public class BarrelSpawner : MonoBehaviour
{
    [SerializeField] private Animator anim;

    public GameObject barrelPrefab;

    public Transform pointA;
    public Transform pointB;

    public float spawnTimeOne = 6;
    public float spawnTimeTwo = 8;

    public Vector3 spawnPosition = new Vector3(-188f, -60f, 0f);

    void Start()
    {
        StartCoroutine(SpawnBarrels()); 
        anim = GetComponentInChildren<Animator>();
    }

    IEnumerator SpawnBarrels()
    {
        while (true)
        {
            GameObject newBarrel = Instantiate(barrelPrefab,spawnPosition,Quaternion.identity);

            BarrelScript barrelScript = newBarrel.GetComponent<BarrelScript>();

            barrelScript.pointA = pointA;
            barrelScript.pointB = pointB;

            float waitTime = UnityEngine.Random.Range(spawnTimeOne, spawnTimeTwo);

            //Debug.Log($"Barrel spawned after {waitTime} seconds");

            yield return new WaitForSeconds(waitTime);
        }
    }
}
 
 
 
 