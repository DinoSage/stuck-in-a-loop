using System.Collections;
using UnityEngine;

public class Villain1 : MonoBehaviour
{
    // Variables
    [SerializeField] private Slash slashPrefab;
    [SerializeField] private float spawnCooldown;
    [SerializeField] private float delay;
    [SerializeField] private ParticleSystem vfx;
    [SerializeField] private GameObject laserPrefab;
    [SerializeField] private float tempSpeed;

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
            //StartCoroutine(SlashPatternStar.Multi(slashPrefab, 3));
            
            /*var emitParams = new ParticleSystem.EmitParams();
            emitParams.velocity = Vector3.up;
            emitParams.position = Vector3.zero;
            vfx.Emit(emitParams, 1);*/
            
            GameObject laser = Instantiate(laserPrefab, transform.position, Quaternion.identity);
            laser.GetComponent<Rigidbody2D>().linearVelocity = Vector3.up * tempSpeed;
            Destroy(laser, spawnCooldown * 2);
        }
    }
    
    // Public Methods
}
