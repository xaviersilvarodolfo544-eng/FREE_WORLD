using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public Camera playerCamera;
    public float damage = 25f;
    public float range = 100f;
    public float fireRate = 0.2f;
    public int ammunition = 30;

    private float nextFireTime;

    public void Shoot()
    {
        if (Time.time < nextFireTime || ammunition <= 0)
            return;

        nextFireTime = Time.time + fireRate;
        ammunition--;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Debug.Log("Alvo atingido: " + hit.collider.name);
        }
    }

    public void Reload()
    {
        ammunition = 30;
    }
}