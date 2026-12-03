using System.Collections;
using UnityEngine;

public class Villain1 : MonoBehaviour
{
    // Variables
    [SerializeField] private SlashProjectile slashPrefab;
    [SerializeField] private float spawnCooldown;
    
    // Unity Methods
    void Start()
    {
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
            SlashProjectile.Spawn(slashPrefab, new SlashProps());
            yield return new WaitForSeconds(spawnCooldown);
        }
    }
    
    // Public Methods
}
