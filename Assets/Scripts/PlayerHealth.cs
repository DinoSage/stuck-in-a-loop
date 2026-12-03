using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    // Variables
    private Coroutine _coroutine;
    
    // Unity Methods
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    
    // Private Methods
    
    // Enumerators
    IEnumerator TriggerGameOver()
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene("GameOverScene");
    }
    
    // Public Methods
    public void Damage()
    {
        if (_coroutine != null) return;
        
        _coroutine = StartCoroutine(TriggerGameOver());
    }
}
