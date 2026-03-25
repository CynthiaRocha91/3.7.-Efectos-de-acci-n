using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Crear la bala
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // Obtener Rigidbody
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        // Movimiento de la bala hacia la derecha
        rb.linearVelocity = Vector2.right * bulletSpeed;

        // Destruir la bala después de 2 segundos
        Destroy(bullet, 2f);
    }
}

