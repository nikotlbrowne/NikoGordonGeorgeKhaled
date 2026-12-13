using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript : MonoBehaviour
{
    private GameObject[] Enemies;
    [SerializeField] private string sceneToLoad;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Enemies = GameObject.FindGameObjectsWithTag("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
            foreach (GameObject enemy in Enemies)
            {
                if (enemy != null)
                {
                    return;
                }
            }
            Debug.Log("All enemies defeated, loading next scene: " + sceneToLoad);

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (GameObject enemy in Enemies)
            {
                if (enemy != null)
                {
                    return;
                }
            }
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
