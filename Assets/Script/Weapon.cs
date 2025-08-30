using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform shooingPoint;
    public GameObject bulletPrefab;
    public float bulletSpeed = 1.0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
            
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, shooingPoint.position, shooingPoint.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.AddForce(shooingPoint.up * bulletSpeed, ForceMode2D.Impulse);

    }
}
