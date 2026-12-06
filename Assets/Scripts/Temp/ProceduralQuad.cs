using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralQuad : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Procedural Quad";
        
        // 1. Define corners
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(0, 0, 0), // 0: Bottom Right
            new  Vector3(-3, 6, 0), // 1: Top Left
            new Vector3(3, 6, 0), // 2: Top Right
        };
        
        // 2. connect vertices into triangles
        int[] triangles = new int[]
        {
            0, 1, 2, // one triangle
        };
        
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        
        GetComponent<MeshFilter>().mesh = mesh;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
