using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    [SerializeField]
    private GameObject[] _enemyPrefab;
    private GameObject _enemy;
    public int _enemySpawnNum;


    void Update()
    {
        if (_enemySpawnNum != 0)
        {
            if (_enemy == null || _enemyPrefab.Length <= 2)
            {
                //StartCoroutine(wait(1f));

                float x = Random.Range(-13f, 13f);
                //int randEnemy = Random.Range(1, _enemyPrefab.Length);
                _enemy = Instantiate(_enemyPrefab[0]) as GameObject;
                _enemy.transform.position = new Vector3(x, 15, 0f);
                _enemy.transform.Rotate(0, 0, 0);
                _enemySpawnNum--;
            }
        }
        else
        {
            //float x = Random.Range(-13f, 13f);
            //int randEnemy = Random.Range(1, _enemyPrefab.Length);
            _enemy = Instantiate(_enemyPrefab[1]) as GameObject;
            _enemy.transform.position = new Vector3(0, 15, 0f);
            _enemy.transform.Rotate(0, 0, 0);
            _enemySpawnNum--;
            //SceneManager.LoadScene("LevelMenu");
        }

    }
    private IEnumerator wait(float waitSecond)
    {
        yield return new WaitForSeconds(waitSecond);
    }
}
