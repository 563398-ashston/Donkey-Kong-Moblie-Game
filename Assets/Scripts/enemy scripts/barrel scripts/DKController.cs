
using UnityEngine;
using System.Collections;

public class DKController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Animator anim;

    [Header("Throwing Timings")]
    [SerializeField] private float spawnTimeOne = 6f;
    [SerializeField] private float spawnTimeTwo = 8f;

    [Header("Barrel Settings")]
    public Transform pointA;
    public Transform pointB;

    public GameObject barrelPrefab;
    public Transform throwPoint;

    [SerializeField] private float throwForce = 8f;
    [SerializeField] private float upwardForce = 4f;

    private void Start()
    {
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }

        StartCoroutine(OpeningSequence());
    }

    IEnumerator OpeningSequence()
    {
        // Play opening roar animation
        anim.SetTrigger("Roar");

        // Play opening roar sound
        AudioManager.instance.PlaySFX("DKRoar");

        // Wait for roar to finish
        yield return new WaitForSeconds(3f);

        // Begin throwing barrels
        StartCoroutine(SpawnBarrels());
    }

    IEnumerator SpawnBarrels()
    {
        while (true)
        {
            float waitTime = Random.Range(spawnTimeOne, spawnTimeTwo);

            yield return new WaitForSeconds(waitTime);

            // Play throwing animation
            anim.SetTrigger("Throw");
        }
    }

    public void ThrowBarrel()
    {
        // Spawn barrel
        GameObject newBarrel = Instantiate(barrelPrefab, throwPoint.position, Quaternion.identity);

        // Apply barrel velocity
        Rigidbody2D rb = newBarrel.GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(throwForce, upwardForce);

        newBarrel.transform.localScale = barrelPrefab.transform.localScale;

        // Assign barrel patrol points
        BarrelScript barrelScript = newBarrel.GetComponent<BarrelScript>();

        barrelScript.pointA = pointA;
        barrelScript.pointB = pointB;
    }
}
