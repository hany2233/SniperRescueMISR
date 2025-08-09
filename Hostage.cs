using UnityEngine;

public class Hostage : MonoBehaviour
{
    public bool rescued = false;
    public AudioClip cheerSound;

    public void OnRescued()
    {
        if (rescued) return;
        rescued = true;
        if (cheerSound != null)
            AudioSource.PlayClipAtPoint(cheerSound, transform.position);
        gameObject.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.HostageRescued();
    }
}
