using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    public DeadManager DeadManager;


    [SerializeField]
    private int _health = 1;
    void Start()
    {
        //_health = 1;
    }
    private void Update()
    {
        if (_health <= 0) 
        {
            DeadManager.Pause();
        }
    }
    public void Hurt(int damage)
    {
        _health -= damage;
        Debug.Log("Player heath: " +  _health);
    }
}
