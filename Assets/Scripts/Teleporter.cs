using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [SerializeField] private Transform destination;

    public bool enemyCanUse = true;
    public bool playerCanUse = true;
    public bool barrelCanUse = true;

    public Transform GetDestination()
    {
        return destination;
    }
}
