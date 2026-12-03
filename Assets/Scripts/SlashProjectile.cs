using UnityEngine;

public class SlashProjectile : MonoBehaviour
{
    // Variables
    private Rigidbody2D _rb;
    private SlashProps _props;
    
    // Unity Methods
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        
        ConfigureSlash();
    }

    void Update()
    {
        
    }
    
    // Private Methods
    private void ConfigureSlash()
    {
        transform.position = _props.Position;
        transform.rotation = Quaternion.FromToRotation(Vector3.right, _props.Direction);
        _rb.linearVelocity = _props.Direction * _props.Speed;
    }
    
    // Enumerators
    
    // Public Methods
    public static void Spawn(SlashProjectile prefab, SlashProps props)
    {
        SlashProjectile slash = Instantiate(prefab);
        slash._props = props;
    }
}
