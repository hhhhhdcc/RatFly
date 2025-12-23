using UnityEngine;
using UnityEngine.UI;

public class GameStartRat : MonoBehaviour
{
    public Button startButton;
    public bool isGameStarted = false;
    public GameObject startGameRat;

    void Start()
    {
        startButton.onClick.AddListener(StartGame);
    }

    public void StartGame()
    {
        isGameStarted = true;
        startButton.gameObject.SetActive(false);
        startGameRat.SetActive(false);  
        Debug.Log("Game Started!");
    }
}
