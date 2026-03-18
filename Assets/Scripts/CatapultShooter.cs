using UnityEngine;

public class CatapultShooter : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject projectilePrefab;
    public float shootForce = 15f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Ray from camera to mouse
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Vector3 targetPoint = hit.point;

            // Direction from launch point to mouse hit
            Vector3 direction = (targetPoint - launchPoint.position).normalized;

            GameObject proj = Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);

            Rigidbody rb = proj.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearVelocity = direction * shootForce;
            }
        }
    }
}