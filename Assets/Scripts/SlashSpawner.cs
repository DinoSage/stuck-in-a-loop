using System.Collections;
using UnityEngine;

public class SlashSpawner : MonoBehaviour
{
    // Variables
    [SerializeField] private GameObject slashPrefab;
    
    // Unity Methods
    void Start()
    {
    }

    void Update()
    {
        
    }
    
    // Private Methods
    
    // Enumerators

    // Public Methods

    public void SpawnSlash(SlashProps props)
    {
        Quaternion rotation = Quaternion.FromToRotation(Vector3.right, props.Direction);
        GameObject slash = Instantiate(slashPrefab, props.Position, rotation);
        slash.GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * props.Speed;
    }
    
}
