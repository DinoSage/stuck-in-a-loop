using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Variables
    [SerializeField] private float degRotatePerSec;

    private InputAction clockwise;
    private InputAction counterClockwise;
    
    // Unity Methods
    void Start()
    {
        clockwise = GetComponent<PlayerInput>().currentActionMap.FindAction("MoveClockwise");
        counterClockwise = GetComponent<PlayerInput>().currentActionMap.FindAction("MoveCounterClockwise");
    }

    void Update()
    {
        Debug.Log("status: " + clockwise.IsPressed());
        int move = CalculateMoveFromInput();
        MovePlayer(move);
    }
    
    // Private Methods

    private int CalculateMoveFromInput()
    {
        if (clockwise.IsPressed() && counterClockwise.IsPressed()) return 0;
        
        if (clockwise.IsPressed() && !counterClockwise.IsPressed()) return -1;

        if (!clockwise.IsPressed() && counterClockwise.IsPressed()) return 1;

        return 0;
    }

    private void MovePlayer(int move)
    {
        transform.RotateAround(Vector3.zero, Vector3.forward, move *  degRotatePerSec * Time.deltaTime);
    }
    
    // Enumerators
    
    // Public Methods
}
