using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    // Start is called before the first frame update
    public int Speed;
    private float deadZone = -30;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {      
        transform.position = transform.position + (Vector3.left * Speed) * Time.deltaTime;
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
