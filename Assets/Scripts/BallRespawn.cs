using UnityEngine;

public class BallRespawn : MonoBehaviour
{
    public Transform[] checkpoints;
    public ParticleSystem burstParticles;
    public float fallThresholdY = -6f;

    private int currentCheckpointIndex = 0;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (transform.position.y < fallThresholdY)
        {
            RespawnAtLastCheckpoint();
        }
    }

    public void ReachCheckpoint(int index)
    {
        SetCheckpoint(index);
    }

    public void SetCheckpoint(int index)
    {
        if (checkpoints == null) return;

        if (index > currentCheckpointIndex && index < checkpoints.Length)
        {
            currentCheckpointIndex = index;
            PlayBurst(Color.cyan);
            if (SoundEffectsManager.Instance != null) SoundEffectsManager.Instance.PlayCheckpoint();
        }
    }

    public void RespawnAtLastCheckpoint()
    {
        if (checkpoints == null || checkpoints.Length == 0) return;

        PlayBurst(Color.red);
        if (GameManager.Instance != null) GameManager.Instance.RegisterFall();
        if (SoundEffectsManager.Instance != null) SoundEffectsManager.Instance.PlayHoleFall();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = checkpoints[currentCheckpointIndex].position + Vector3.up * 0.4f;
    }

    private void PlayBurst(Color color)
    {
        if (burstParticles == null) return;

        burstParticles.transform.position = transform.position;
        var main = burstParticles.main;
        main.startColor = color;
        burstParticles.Play();
    }
}