using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Movement : MonoBehaviour
{
    [SerializeField] private float _speedWalk;


    private CharacterController _characterController;
    private Vector3 _walkDirection;
    public Rigidbody2D rb;



    private void Start()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(x* _speedWalk, 0); 
    }

    //private void FixedUpdate()
    //{
    //    //Walk(_walkDirection);
    //}

    //private void Walk(Vector3 direction)
    //{
    //    _characterController.Move(direction * _speedWalk * Time.fixedDeltaTime);
    //}

    private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    {
        Debug.Log("калізія!");

    }
}
