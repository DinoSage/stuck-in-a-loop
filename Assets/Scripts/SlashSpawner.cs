using System.Collections;
using UnityEngine;

public class SlashSpawner : MonoBehaviour
{
    // Variables
    [SerializeField] private GameObject slashPrefab;
    [SerializeField] private float spawnDuration;
    [SerializeField] private float slashSpeed;
    
    // Unity Methods
    void Start()
    {
        if (spawnDuration < 2f) spawnDuration = 2f;
        StartCoroutine(SpawnSlash());
    }

    void Update()
    {
        
    }
    
    // Private Methods
    
    // Enumerators

    IEnumerator SpawnSlash()
    {
        while (true)
        {
            GameObject slash = Instantiate(slashPrefab, Vector3.zero, Quaternion.identity);
            slash.GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * slashSpeed;
            yield return new WaitForSeconds(spawnDuration);
        }
    }
    
    // Public Methods
    
}
