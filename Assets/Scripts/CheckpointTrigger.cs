using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    public int checkpointIndex = 1; // Set 1 for first checkpoint, 2 for second, etc.

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BallRespawn respawn = other.GetComponent<BallRespawn>();
            if (respawn != null)
            {
                respawn.ReachCheckpoint(checkpointIndex);
            }
        }
    }
}