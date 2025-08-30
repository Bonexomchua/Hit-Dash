using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float time;
    public float speed;
    public GameObject Player;
    // Start is called before the first frame update
    void Start()
    {

       // Debug.Log("2");
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        Player = GameObject.FindGameObjectWithTag("Player");
        Vector3 direction = Player.transform.position - transform.position;
        rb.velocity = new Vector2(direction.x, direction.y).normalized * speed;
        Destroy(this.gameObject, time);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

            Destroy(this.gameObject);
            Debug.Log("Hit");
    }
}
