using UnityEngine;

public class BallAudio : MonoBehaviour
{
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (SoundEffectsManager.Instance != null && rb != null)
        {
            if (Time.timeScale == 0f)
                SoundEffectsManager.Instance.UpdateRollSound(0f);
            else
                SoundEffectsManager.Instance.UpdateRollSound(rb.linearVelocity.magnitude);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (SoundEffectsManager.Instance == null) return;

        // Ignore floor touches; play crisp click on wall hits
        if (Mathf.Abs(collision.contacts[0].normal.y) < 0.5f)
        {
            SoundEffectsManager.Instance.PlayWallHit(collision.relativeVelocity.magnitude);
        }
    }
}
