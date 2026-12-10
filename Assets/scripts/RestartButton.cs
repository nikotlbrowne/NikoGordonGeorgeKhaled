using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RestartButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        GetComponent<Button>().onClick.AddListener(RestartGame);
    }
    private void OnDisable()
    {
        GetComponent<Button>().onClick.RemoveListener(RestartGame);
    }
    private void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
