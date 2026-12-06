using System.Collections;
using UnityEngine;

public static class SlashPatternRing
{
    // Variables
    private const float SPEED = 2f;
    private const int ANGLE_DEG = 18;
    
    // Private Methods
    private static void SpawnSingle(SlashProjectile slashPrefab)
    {
        int ringCount = 360 / ANGLE_DEG;
        int rIdx = Random.Range(0, ringCount);
        for (int i = 0; i < ringCount; i += 1)
        {
            SlashProps slashProps = new SlashProps();
            float dx = Mathf.Cos(Mathf.Deg2Rad * i * ANGLE_DEG);
            float dy = Mathf.Sin(Mathf.Deg2Rad * i * ANGLE_DEG);
            slashProps.Direction = new Vector2(dx, dy);
            slashProps.Position = new Vector2(dx, dy);
            slashProps.Speed = SPEED;
            
            if (rIdx != i && (rIdx + 1 % ringCount) != i) SlashProjectile.Spawn(slashPrefab, slashProps);
        }
    }
        
    // Public Methods
    public static IEnumerator Multi(SlashProjectile slashPrefab, int count, float delay)
    {
        for (int i = 0; i < count; i += 1)
        {
            SpawnSingle(slashPrefab);
            yield return new WaitForSeconds(delay);
        }
    }
    
    public static IEnumerator Single(SlashProjectile slashPrefab)
    { 
        SpawnSingle(slashPrefab);
        yield return null;
    }
}
