using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{

    public GameObject cameraa;
    public Vector3 campos;
    // Start is called before the first frame update
    void Start()
    {
      cameraa.transform.position = GameObject.Find("Player").transform.position + campos;
    }

    // Update is called once per frame
    void Update()
    {
        cameraa.transform.position = GameObject.Find("Player").transform.position + campos;
    }
}
