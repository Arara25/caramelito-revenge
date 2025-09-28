using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LoadingScene : MonoBehaviour
{
    public static string nextScene;

    public  static void CarregarCena(string sceneName) 
    { 
        nextScene = sceneName;
        SceneManager.LoadScene("Loading");
    }

    void Start()
    {
        StartCoroutine(LoadAsyncScene());
    }

    public IEnumerator LoadAsyncScene()
    {
        

        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(nextScene);
        operation.allowSceneActivation = false;

        
        while (!operation.isDone)
        {
           
            if (operation.progress >= 0.9f)
            {
                
                operation.allowSceneActivation = true;
            }

            yield return null;
        }

    }


}
