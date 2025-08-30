using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditor;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float movSpeed;
    Rigidbody2D rb;
    public Camera cam;
    public Vector2 mousepos;

    private float activeMoveSpeed;
    public float dashSpeed;
    public float dashCoolDown=1f, dashLength = .5f;

    private float dashCounter;
    private float dashCoolCounter;
    BoxCollider2D BCL2;
    // Start is called before the first frame update
    void Start()
    {
        activeMoveSpeed = movSpeed;
        rb = GetComponent<Rigidbody2D>();
        BCL2= GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 PlayerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        rb.velocity = PlayerInput * activeMoveSpeed;
        mousepos = cam.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetButtonDown("Jump"))
        {
            BCL2.isTrigger = true;
            if(dashCoolCounter <= 0 && dashCounter <=0)
            {
                activeMoveSpeed = dashSpeed;
                dashCounter = dashLength;
            }
        }

        if (dashCounter >0 )
        {
            dashCounter -= Time.deltaTime;
            if(dashCounter <= 0)
            {
                activeMoveSpeed = movSpeed;
                dashCoolCounter = dashCoolDown;
            }
        }

        if(dashCoolCounter >0 )
        {
            dashCoolCounter -= Time.deltaTime;
            BCL2.isTrigger = false;
        }




    }
    private void FixedUpdate()
    {
        Vector2 lookdir = mousepos - rb.position;
        float angle = Mathf.Atan2(lookdir.y, lookdir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }
}
