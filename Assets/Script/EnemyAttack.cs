using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public GameObject Player;
    public float speed;
    private float distance;
    public GameObject bulletPrefab;
    public Transform shootingPoint;
    Vector2 direction;
    float timer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        timer += Time.deltaTime;
        if( timer > 2 ) {
            timer = 0;
            Shoot();
        }
        distance = Vector2.Distance(transform.position, Player.transform.position);
        direction = Player.transform.position - transform.position;
        transform.position = Vector2.MoveTowards(this.transform.position, Player.transform.position, speed *Time.deltaTime);
        //  Shoot();
    }

    void Shoot()
    {
        Debug.Log("1");
        GameObject bullet = Instantiate(bulletPrefab, shootingPoint.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        //rb.AddForce(direction * speed, ForceMode2D.Impulse);
    }
}
