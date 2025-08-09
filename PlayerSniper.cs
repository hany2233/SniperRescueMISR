using UnityEngine;

public class PlayerSniper : MonoBehaviour
{
    public Camera sniperCamera; // camera for scope
    public float zoomFOV = 20f;
    public float normalFOV = 60f;
    public float fireRate = 1.0f; // shots per second
    private float lastFireTime = 0f;
    public LayerMask shootMask; // targets layer mask

    void Update()
    {
        // Toggle scope via right mouse button (for editor)
        if (Input.GetMouseButtonDown(1))
            ToggleScope();

        // Fire on left mouse / touch
        if (Input.GetMouseButtonDown(0))
        {
            TryFire();
        }
    }

    public void ToggleScope()
    {
        if (sniperCamera == null) return;
        if (Mathf.Approximately(sniperCamera.fieldOfView, normalFOV)) sniperCamera.fieldOfView = zoomFOV;
        else sniperCamera.fieldOfView = normalFOV;
    }

    public void TryFire()
    {
        if (Time.time - lastFireTime < 1f / fireRate) return;
        lastFireTime = Time.time;

        if (sniperCamera == null) return;

        Ray ray = sniperCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 1000f, shootMask))
        {
            var hostage = hit.collider.GetComponent<Hostage>();
            if (hostage != null)
            {
                hostage.OnRescued();
                return;
            }

            var target = hit.collider.GetComponent<TargetDummy>();
            if (target != null)
            {
                target.OnKilled();
                return;
            }
        }
    }
}
