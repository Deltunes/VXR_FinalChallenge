using UnityEngine;

public class SpookySoundTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip spookyClip;
    [SerializeField] private Transform playerHead;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float distanceBehind = 2f;
    [SerializeField] private float heightOffset;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private bool hasPlayed;

    private void OnTriggerEnter(Collider other)
    {
        if (hasPlayed || spookyClip == null || !IsPlayer(other))
        {
            return;
        }

        Transform head = playerHead != null ? playerHead : other.transform;
        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < 0.001f)
        {
            forward = Vector3.forward;
        }

        Vector3 soundPosition = head.position - forward * distanceBehind + Vector3.up * heightOffset;
        AudioSource.PlayClipAtPoint(spookyClip, soundPosition, volume);
        hasPlayed = true;
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag(playerTag) || other.transform.root.CompareTag(playerTag);
    }
}
