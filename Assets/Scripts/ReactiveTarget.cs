using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReactiveTarget : MonoBehaviour
{
    private EnemyAI _enemyAI;

    [SerializeField]
    public int health = 3;

    void Start()
    {
        _enemyAI = GetComponent<EnemyAI>();
    }

    public void ReactToHit()
    {
        if (_enemyAI != null)
            health--;

        if (health <= 0 )
            _enemyAI.SetAlive(false);    
    }
}
