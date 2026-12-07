using System;
using UnityEngine;

public class Slash : MonoBehaviour
{
    // Variables
    [SerializeField] private GameObject warningZonePrefab;
    
    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private SlashProps _props;
    private float _spawnTime;
    private GameObject _warningInstance;
    
    // Unity Methods
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();
        _spawnTime = Time.time;
        _sr.enabled = false;
        
        _warningInstance = Instantiate(warningZonePrefab);
        _warningInstance.GetComponent<SlashWarningZone>().ConfigureZoneValues(_props.Angle, _props.Direction);
    }

    void Update()
    {
        if (!_sr.enabled && Time.time - _spawnTime > _props.Delay)
        {
            ActivateSlash();
            Destroy(_warningInstance);
            _sr.enabled = true;
        }
        
        UpdateSlashSize();
    }
    
    public void OnBecameInvisible()
    {
        if (_sr.enabled)
        {
            Destroy(gameObject);
        }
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
    private void ActivateSlash()
    {
        transform.position = _props.Position;
        transform.rotation = Quaternion.FromToRotation(Vector3.right, _props.Direction);
        _rb.linearVelocity = _props.Direction.normalized * _props.Speed;
        //transform.localScale = new  Vector3(_props.ScaleX, _props.ScaleY, 1f);
    }

    private void UpdateSlashSize()
    {
        float d = transform.position.magnitude;
        float s = 2f * d * Mathf.Atan(_props.Angle * Mathf.Deg2Rad / 2f);
        transform.localScale = new Vector3(s, s, 1f);
    }
    
    // Enumerators
    
    // Public Methods
    public static void Spawn(Slash prefab, SlashProps props)
    {
        Slash slash = Instantiate(prefab);
        slash._props = props;
    }
}
