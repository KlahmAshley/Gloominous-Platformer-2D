using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class SceneChanger : Singleton<SceneChanger>
{
    public bool isReplay = false;
    public List<InputRoot> inputRecording = new List<InputRoot>();
    public int current_level = 0;
    public static event Action PlayerDied;

    public void SetSceneByInt(int scene)
    {
        SceneManager.LoadScene(scene);
        current_level = scene;
    }

    public void SetSceneByName(string name)
    {
        SceneManager.LoadScene(name);
        switch (name) {
            case "Scene 1":
                current_level = 1;
                break;
            case "Scene 2":
                current_level = 2;
                break;
            case "Scene 3":
                current_level = 3;
                break;
        }
    }

    public void LoadReplayScene()
    {
        if (!isReplay)
        {
            PlayerDied?.Invoke();
        }
        isReplay = !isReplay;
        InputReader inputReader = FindFirstObjectByType<InputReader>().GetComponent<InputReader>();
        inputRecording = inputReader.inputRecording;
        ReloadScene();
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
