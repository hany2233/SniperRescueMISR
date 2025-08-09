using UnityEngine;

public class TargetDummy : MonoBehaviour
{
    public bool isDead = false;
    public AudioClip gunShotSound;

    public void OnKilled()
    {
        if (isDead) return;
        isDead = true;
        if (gunShotSound != null)
            AudioSource.PlayClipAtPoint(gunShotSound, transform.position);
        gameObject.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.TargetKilled();
    }
}
