using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    // Variables
    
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
    public void Damage()
    {
        SceneManager.LoadScene("GameOverScene");
    }
}
