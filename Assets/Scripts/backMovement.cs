using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class backMovement : MonoBehaviour
{

    [SerializeField]
    float speed;
    private Transform back_Transform;
    private float back_size;
    private float back_pos;
    void Start()
    {
        back_Transform = GetComponent<Transform>();
        back_size = GetComponent<SpriteRenderer>().bounds.size.y;
    }

    private void FixedUpdate()
    {
        speed -= 0.01f;
    }
    void Update()
    {
        
        back_pos += speed * Time.deltaTime;
        back_pos = Mathf.Repeat(back_pos, back_size);
        back_Transform.position = new Vector3(0, back_pos, 0);
    }
}
