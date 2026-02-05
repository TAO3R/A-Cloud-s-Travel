using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public int houseOnFire;

    private void Awake()
    {
        houseOnFire = 0;
    }

    private void Update()
    {
        if (houseOnFire == 0)
        {
            NextLevel();
        }
    }

    public void NextLevel()
    {
        Invoke(nameof(LoadNextLevel), 1f);
    }

    public void LoadNextLevel()
    {
        if (SceneManager.GetActiveScene().buildIndex == 5)
        {
            SceneManager.LoadScene(7);
        }
        else if (SceneManager.GetActiveScene().buildIndex == 11)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
