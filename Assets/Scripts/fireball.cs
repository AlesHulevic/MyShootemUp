using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class fireball : MonoBehaviour
{
    public float speed = 50;
    public int damage = 1;
    public int rateOfSpeed = 600;

    void Update()
    {
        transform.Translate(0, speed * Time.deltaTime, 0);
    }


    private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    {
        


        PlayerCharacter player = collision.gameObject.GetComponent<PlayerCharacter>();
        if (player != null)
        {
            player.Hurt(damage);
        }

        ReactiveTarget target = collision.gameObject.GetComponent<ReactiveTarget>();
        if (target != null)
        {
            target.ReactToHit();
        }






        Destroy(gameObject);

    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    Debug.Log(other.name);
    //    Debug.Log("ענûדונ!");


    //    PlayerCharacter player = other.GetComponent<PlayerCharacter>();
    //    if(player != null )
    //    {
    //        player.Hurt(damage);
    //    }
        
    //    ReactiveTarget target = other.GetComponent<ReactiveTarget>();
    //    if (target != null)
    //    {
    //        target.ReactToHit();
    //    }
    //    //חם³רקûצü סאל ראנ
    //    Destroy(gameObject);

    //}
}
