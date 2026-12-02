using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class enemyScript : MonoBehaviour
{
    GameObject target;
    public float Speed = 0.125f;
    public float enemyHealth;
    // Start is called before the first frame update
    void Start()
    {
        enemyHealth = 3;
        target = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
        }

        if (target != null)
        {
            Vector3 PlayerPosition = target.transform.position;
            Vector3 Position = Vector3.MoveTowards(transform.position, PlayerPosition, Speed *Time.deltaTime);
            transform.position = Position ;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            enemyHealth -= 1;
        }
    }
}
