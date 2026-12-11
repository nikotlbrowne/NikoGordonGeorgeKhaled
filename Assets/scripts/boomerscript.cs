using UnityEngine;

public class boomerscript : MonoBehaviour
{
    public float fireRate = 2f;
    public float angleChange = 20f;
    private float nextFireTime = 0f;
    public GameObject bulletPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        transform.GetChild(0).Rotate(transform.forward * 100f * Time.fixedDeltaTime);
        if (Time.time >= nextFireTime)
        {
            Debug.Log("Boomer firing bullets");
            nextFireTime = Time.time + fireRate;
            for (float i = angleChange; i <= angleChange + 359; i += 11.25f)
            {
                GameObject bullet1 = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                bullet1.transform.Rotate(0f, 0f, i);
                bullet1.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
            }
            angleChange +=20f;
        }
    }
}
