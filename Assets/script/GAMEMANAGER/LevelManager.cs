using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private static LevelManager _instance;
    public static LevelManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<LevelManager>();
                if (_instance == null)
                {
                    GameObject LM = Instantiate(Resources.Load<GameObject>("Game Control/LevelManager"));
                    _instance = LM.GetComponent<LevelManager>();
                }
            }
            return _instance;

        }
    }

    public void ChangeLevel(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }
}
