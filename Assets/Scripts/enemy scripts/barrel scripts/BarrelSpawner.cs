
using UnityEngine;
using System.Collections;

public class BarrelSpawner : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private float spawnTimeOne = 6f;
    [SerializeField] private float spawnTimeTwo = 8f;

    private void Start()
    {
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
           

        StartCoroutine(SpawnBarrels());
    }

    IEnumerator SpawnBarrels()
    {
        while (true)
        {
            float waitTime = Random.Range(spawnTimeOne, spawnTimeTwo);

            yield return new WaitForSeconds(waitTime);

            //anim.SetTrigger("Throw");
        }
    }
}
