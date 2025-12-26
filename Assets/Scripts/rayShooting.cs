using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class rayShooting : MonoBehaviour
{



    [SerializeField]
    private GameObject[] _fireballsPrefab;
    private GameObject _fireball;


    [SerializeField]
    public float ShootSpeed = 10.0f; // Скорострельность


    public float ShootTimer = 0.0f; // Стандартное время выстрела(не трогать)

    private void Start()
    {
       // OnGUI();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;


        
    }
    private void Update()
    {
        //аўматаматычная стэляніна, але трэба разабрацца як наладзіць хуткасць стрэляніны
        if (Input.GetMouseButton(0))

        //паўаўтаматычная стэляніна
        //if (Input.GetMouseButtonDown(0))
        {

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


            //промневая стрэляніна
            //Vector3 screenCenter = new Vector3(Screen.width / 2, Screen.height / 2, 0);
            //Ray ray = _camera.ScreenPointToRay(screenCenter);
            //RaycastHit hit;

            //if (Physics.Raycast(ray, out hit))
            //{
            //    GameObject hitObject = hit.transform.gameObject;
            //    ReactiveTarget target = hitObject.GetComponent<ReactiveTarget>();

            //    if (target != null)
            //    {
            //        target.ReactToHit();
            //    }
            //    else
            //    {
            //        StartCoroutine(SphereInicatorCoroutine(hit.point));
            //        Debug.DrawLine(this.transform.position, hit.point, Color.red, 2);
            //    }
            //}

        }
    }

    //private void OnGUI()
    //{
    //    int size = 12;
    //    float posX = _camera.pixelWidth / 2 - size / 4;
    //    float posY = _camera.pixelHeight / 2 - size / 2;
    //    GUI.Label(new Rect(posX, posY, size, size), "*");
    //}

    //private IEnumerator SphereInicatorCoroutine(Vector3 pos)
    //{
    //    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
    //    sphere.transform.position = pos;

    //    yield return new WaitForSeconds(2);
    //    Destroy(sphere);
    //}
}




