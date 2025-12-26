using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 5;
    public float obstacleRange = 5;
    public bool _alive = true;



    [SerializeField]
    private GameObject[] _fireballsPrefab;

    private GameObject _fireball;

    //[SerializeField]
    //private GameObject fireball111;



    [SerializeField]
    public float ShootSpeed = 10.0f; // Скорострельность


    private float ShootTimer = 0.0f; // Стандартное время выстрела(не трогать)


    private float rightLeft;


    void Start()
    {
        rightLeft = Random.Range(-1, 2);
        _alive = true;
    }

    private void Update()
    {

        transform.Translate(rightLeft * Time.deltaTime * speed, speed * Time.deltaTime, 0);


        Debug.Log("час"+ShootTimer); 
        if(this.transform.position.y<=-12)
            Destroy(this.transform.gameObject);

        if (ShootTimer <= 0)
        {
            ShootTimer = ShootSpeed;

            int randFireball = Random.Range(1, _fireballsPrefab.Length);
            _fireball = Instantiate(_fireballsPrefab[randFireball]) as GameObject;
            _fireball.transform.position = transform.TransformPoint(Vector3.up * 2f);
            _fireball.transform.rotation = transform.rotation;
        }
        if (ShootTimer > 0)
        {
            Debug.Log("мінус");
            ShootTimer -= Time.deltaTime;
        }



        



        //StartCoroutine(wait());


        //if (_alive)
        //{
        //    float rightLeft = Random.Range(-1, 1);

        //    transform.Translate(rightLeft * Time.deltaTime * speed, speed * Time.deltaTime, 0);

        //    Ray ray =  new Ray(transform.position,transform.up);
        //    RaycastHit hit;

        //    if(Physics.Raycast(ray,out hit))
        //    {
        //        GameObject hitObject = hit.transform.gameObject;
        //        Debug.Log(hitObject.name+"   "+ hitObject);

        //        if (hitObject.GetComponent<CharacterController>()) 
        //        {

        //            //int randFireball = Random.Range(1, _fireballsPrefab.Length);
        //            //кідаем рандомны тып стрэлу па гульцу
        //            for (int i =0; i<10; i++)
        //            {

        //                _fireball = Instantiate(_fireballsPrefab[randFireball]) as GameObject;
        //                _fireball.transform.position = transform.TransformPoint(Vector3.up * 2f);
        //                _fireball.transform.rotation = transform.rotation;

        //               // StartCoroutine(wait(5f));
        //            }
        //        }
        //    }
        //}
    }


    //private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    //{
    //    Debug.Log("калізія кулі!");

    //    PlayerCharacter player = collision.gameObject.GetComponent<PlayerCharacter>();
    //    if (player != null)
    //    {
    //        player.Hurt(2);
    //    }

    //    ReactiveTarget target = collision.gameObject.GetComponent<ReactiveTarget>();
    //    if (target != null)
    //    {
    //        target.ReactToHit();
    //    }
    //    //знішчыць сам шар
    //    Destroy(gameObject);

    //}


    public void SetAlive(bool alive)
    {
        _alive = alive;

        if(_alive==false)
            Destroy(this.transform.gameObject);
    }


    private IEnumerator wait()
    {
        yield return new WaitForSeconds(5f);

    }


    private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    {



        PlayerCharacter player = collision.gameObject.GetComponent<PlayerCharacter>();
        if (player != null)
        {
            player.Hurt(5);
            Destroy(this.transform.gameObject);
        }
        else
            rightLeft = rightLeft * -1;


    }
    }
