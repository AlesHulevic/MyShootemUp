using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadManager : MonoBehaviour
{
    public GameObject deadMenuUI;
    private bool isPaused = false;
    public GameObject player;

    public void Back()
    {
        SceneManager.LoadScene("LevelMenu");
    }

    public void LoadCorrentLevel()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 0);
        //Resume();
    }


    private void Start()
    {
       
        Resume();
        
        deadMenuUI.SetActive(false);
    }


    public void Resume()
    {

        player.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        deadMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Pause()
    {
        player.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        deadMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
}
