using System;
using UnityEngine;

public class Slash : MonoBehaviour
{
    // Variables
    [SerializeField] private GameObject warningZonePrefab;
    
    private Rigidbody2D _rb;
    private SlashProps _props;
    
    // Unity Methods
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        
        ConfigureSlash();
    }

    void Update()
    {
        
    }
    
    public void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerHealth>().Damage();
            Destroy(gameObject);
        }
    }

    // Private Methods
    private void ConfigureSlash()
    {
        transform.position = _props.Position;
        transform.rotation = Quaternion.FromToRotation(Vector3.right, _props.Direction);
        _rb.linearVelocity = _props.Direction.normalized * _props.Speed;
        transform.localScale = new  Vector3(_props.ScaleX, _props.ScaleY, 1f);
    }
    
    // Enumerators
    
    // Public Methods
    public static void Spawn(Slash prefab, SlashProps props)
    {
        Instantiate(warningZonePrefab);
        Slash slash = Instantiate(prefab);
        slash._props = props;
    }
}
