using UnityEngine;

public class SlashWarningZone : MonoBehaviour
{
    // Variables
    private const float MAGNITUDE_MULTIPLIER = 10f;
    
    private float _angleDeg;
    private Vector3 _direction;
    
    // Unity Methods
    void Start()
    {
        ConstructZone();
    }
    
    // Private Methods
    private void ConstructZone()
    {
        Vector2 leftPerp = new Vector2(-_direction.y, _direction.x);
        Vector2 rightPerp = new Vector2(_direction.y, -_direction.x);
        Vector2 leftPoint = Vector3.RotateTowards(_direction, leftPerp, _angleDeg * Mathf.Deg2Rad / 2f, 0f);
        Vector2 rightPoint = Vector3.RotateTowards(_direction, rightPerp, _angleDeg * Mathf.Deg2Rad /2f, 0f);
        
        // Fix point distance to be off-screen
        leftPoint = leftPoint.normalized *  MAGNITUDE_MULTIPLIER;
        rightPoint = rightPoint.normalized * MAGNITUDE_MULTIPLIER;

        Mesh mesh = new Mesh();

        // 1. Construct Vertices
        Vector3[] vertices = new Vector3[]
        {
            Vector3.zero, // 0 - center
            leftPoint, // 1 - left corner
            rightPoint, // 2 - right corner
        };
        
        Debug.Log("LeftPoint : " + leftPoint);
        Debug.Log("RightPoint : " + rightPoint);

        // 2. Construct Triangle
        int[] triangles = new int[]
        {
            0, 1, 2
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }

    // Public Methods
    
    // Should be called write after Instantiate
    public void ConfigureZoneValues(float angle, Vector3 dir)
    {
        this._angleDeg = angle;
        this._direction = dir;
    }
    
}
