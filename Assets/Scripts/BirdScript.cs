using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public int power;
    public Logic logic;
    public bool birdIsAlive = true;
    public AudioSource Sound;
    public float rotationSpeed = 180f;
    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logic>();
    }

    // Update is called once per frame
    void Update()
    {
        float rotationStep = rotationSpeed * Time.deltaTime *2;
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive)
        {
            myRigidBody.velocity = Vector2.up * power;
            Sound.Play();
            transform.rotation = Quaternion.Euler(0, 0, 70);
        }
        transform.rotation *= Quaternion.Euler(0, 0, -rotationStep);
        if (transform.position.y < -14 || transform.position.y > 12.5)
        {
            birdIsAlive = false;
            logic.GameOver();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        birdIsAlive = false;
        logic.GameOver();
    }
}
