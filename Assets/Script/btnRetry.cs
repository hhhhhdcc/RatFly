using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class btnRetry : MonoBehaviour
{
    public Button retryButton;

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void ShowButton()
    {
        gameObject.SetActive(true);

    }

    public void ReloadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}