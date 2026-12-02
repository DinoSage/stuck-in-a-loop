using System.Collections;
using UnityEngine;

public class Villain1 : MonoBehaviour
{
    // Variables
    [SerializeField] private float spawnCooldown;
    
    private SlashSpawner _slashSpawner;
    
    // Unity Methods
    void Start()
    {
        _slashSpawner = GameObject.FindGameObjectWithTag("Spawner").GetComponent<SlashSpawner>();
        if (spawnCooldown <= 0f) spawnCooldown = 2f;
        
        StartCoroutine(ConstantSpawnSlash());
    }

    void Update()
    {
        
    }
    
    // Private Methods
    
    // Enumerators
    IEnumerator ConstantSpawnSlash()
    {
        while (true)
        {
            _slashSpawner.SpawnSlash(new SlashProps());
            yield return new WaitForSeconds(spawnCooldown);
        }
     }
    
    // Public Methods
}
