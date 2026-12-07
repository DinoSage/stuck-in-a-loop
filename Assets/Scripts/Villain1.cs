using System.Collections;
using UnityEngine;

public class Villain1 : MonoBehaviour
{
    // Variables
    [SerializeField] private Slash slashPrefab;
    [SerializeField] private float spawnCooldown;
    [SerializeField] private float delay;

    private GameObject _player;
    
    // Unity Methods
    void Start()
    {
        if (spawnCooldown <= 0f) spawnCooldown = 2f;
        
        StartCoroutine(ConstantSpawnSlash());
        _player =  GameObject.FindWithTag("Player");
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
            yield return new WaitForSeconds(spawnCooldown);
            /*SlashProps props = new SlashProps();
            props.Direction = _player.transform.position;
            props.Position =  Vector3.zero;
            SlashProjectile.Spawn(slashPrefab, props);*/
            
            //SlashPatternRing.Spawn(slashPrefab);
            //SlashPatternSpiral.Spawn(slashPrefab);
            //StartCoroutine(SlashPatternSpiral.Coroutine(slashPrefab, delay));
            //StartCoroutine(SlashPatternRing.Attack(slashPrefab));
            //StartCoroutine(SlashPatternBarrage.Single(slashPrefab));
            //StartCoroutine(SlashPatternFakeout.Attack(slashPrefab));
            StartCoroutine(SlashPatternRing.Multi(slashPrefab, 4, 1f));
        }
    }
    
    // Public Methods
}
