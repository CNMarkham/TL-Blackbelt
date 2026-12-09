using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    GameObject target;
    public float Speed = 0.125f;
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            Vector3 OffsetY = new Vector3(1, 0.4f, 0);
            Vector3 PlayerPosition = target.transform.position;
            Vector3 Position = Vector3.Lerp(transform.position, PlayerPosition + OffsetY, Speed);
            transform.position = Position;
        }
    }
}
