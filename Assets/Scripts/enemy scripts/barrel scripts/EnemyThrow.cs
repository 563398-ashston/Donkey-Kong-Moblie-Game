
using UnityEngine;

public class EnemyThrow : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public GameObject barrelPrefab;
    public Transform throwPoint;

    [SerializeField] private float throwForce = 8f;
    [SerializeField] private float upwardForce = 4f;

    public void ThrowBarrel()
    {
        AudioManager.instance.PlaySFX("DKRoar");


        GameObject newBarrel = Instantiate(barrelPrefab, throwPoint.position, Quaternion.identity);

        Rigidbody2D rb = newBarrel.GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(throwForce, upwardForce);

        newBarrel.transform.localScale = barrelPrefab.transform.localScale;

        BarrelScript barrelScript = newBarrel.GetComponent<BarrelScript>();

        barrelScript.pointA = pointA;
        barrelScript.pointB = pointB;
    }
}
