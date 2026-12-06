using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public void GoToScene2()
    {
        SceneManager.LoadScene("Sahne 2");
    }
}