using System;
using UnityEditor;
using UnityEngine;

public class DestroyOnOutOfBounds : MonoBehaviour
{
    private const float DESTROY_DELAY = 1f;
    
    // Variables
    
    // Unity Methods
    
    // Private Methods
    
    // Enumerators
    
    // Public Methods
    public void OnBecameInvisible()
    {
        Destroy(gameObject, DESTROY_DELAY);
    }
}
