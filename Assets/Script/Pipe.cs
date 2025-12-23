using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    public float speed;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        MovePipe();
    }
    public void MovePipe()
    {

        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}
