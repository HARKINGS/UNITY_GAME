using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [SerializeField] private GameObject muzzle;
    // [SerializeField] private GameObject fireEffect;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform firePos;
    [SerializeField] private float TIME_BTW_FIRE = 0.2f; // Khoảng cách giữa các lần bắn đạn
    [SerializeField] private float bulletForce; // Lực đạn khi bắn ra
    private float timeBwtFire; // Bộ đếm ngược hồi chiêu bắn đạn

    void Update()
    {
        RotateWeapon();
        timeBwtFire -= Time.deltaTime;
        if (Mouse.current.leftButton.wasPressedThisFrame && timeBwtFire <= 0)
            WeaponAttack();
        // 0: Left-click
        // 1: Right-click
        // 2: Middle-click
    }

    void RotateWeapon()
    {
        // Lấy vị trí chuột bằng InputSystem
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        // nearClipPlane = khoảng cách nhỏ nhất từ camera đến world → dùng tạm để xác định z.

        // Vector hướng từ weapon đến chuột
        Vector3 direction = worldPos - transform.position;
        direction.z = 0f;

        // Xoay object theo hướng chuột
        transform.right = direction;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Xoay vũ khí theo đúng hướng (flip weapon)
        if (angle > 90f || angle < -90f)
            transform.localScale = new Vector3(1, -1, 1);
        else transform.localScale = new Vector3(1, 1, 1);
    }

    void WeaponAttack()
    {
        timeBwtFire = TIME_BTW_FIRE;
        // Gọi Quaternion.identity với Instantiate, có nghĩa là sẽ khởi tạo một object mà không có xoay vòng
        GameObject bulletTmp = Instantiate(bullet, firePos.position, Quaternion.identity);

        // Effect
        Instantiate(muzzle, firePos.position, transform.rotation, transform);
        // Instantiate(fireEffect, firePos.position, transform.rotation, transform);

        Rigidbody2D rb = bulletTmp.GetComponent<Rigidbody2D>();
        rb.AddForce(transform.right * bulletForce, ForceMode2D.Impulse);
    }
}
