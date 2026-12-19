using UnityEngine;

public class HoleTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BallRespawn respawn = other.GetComponent<BallRespawn>();
            if (respawn != null)
            {
                respawn.RespawnAtLastCheckpoint();
            }
        }
    }
}