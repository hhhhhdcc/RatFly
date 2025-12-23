using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeController : MonoBehaviour
{
    public GameObject pipePrefab;
    private float countDown;
    public float timeDuration;
    public List<GameObject> pipes = new List<GameObject>();
    public RatController ratController;
    private void Awake()
    {
        countDown = timeDuration;
    }

    void Update()
    {
        
        if (ratController.isGameOver) return;

        if (ratController.isStart == true)
        {
            countDown -= Time.deltaTime;
            if (countDown <= 0)
            {
                var newPipe = Instantiate(pipePrefab, new Vector3(3, Random.Range(-6.3f, -0.6f), 0), Quaternion.identity);
                countDown = timeDuration;
                pipes.Add(newPipe);
            }
            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                if (pipes[i].transform.position.x < -7f)
                {
                    Destroy(pipes[i]);
                    pipes.RemoveAt(i);
                }
            }
        }
    }
    
}