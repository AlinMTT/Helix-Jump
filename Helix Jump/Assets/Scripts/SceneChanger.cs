using UnityEngine;
using UnityEngine.SceneManagement; // Necesar pentru incarcarea scenelor

public class SceneChanger : MonoBehaviour
{
    // Functie publica pentru a fi vizibila in Unity Editor
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Sau poti folosi indexul scenei din Build Settings:
    public void ChangeSceneByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}