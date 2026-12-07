using System.Collections;
using UnityEngine;

public static class SlashPatternRing
{
    // Variables
    private static float SPEED = 10f;
    private static int ANGLE = 18;
    private static float  DELAY = 1.5f;
    private static float MULTI_DELAY = 2f;
    
    // Private Methods
    private static void SpawnSingle(Slash slashPrefab)
    {
        int ringCount = 360 / ANGLE;
        int rIdx = Random.Range(0, ringCount);
        for (int i = 0; i < ringCount; i += 1)
        {
            SlashProps slashProps = new SlashProps();
            float dx = Mathf.Cos(Mathf.Deg2Rad * i * ANGLE);
            float dy = Mathf.Sin(Mathf.Deg2Rad * i * ANGLE);
            slashProps.Direction = new Vector2(dx, dy);
            slashProps.Position = new Vector2(dx, dy);
            slashProps.Speed = SPEED;
            slashProps.Angle = ANGLE;
            slashProps.Delay = DELAY;
            if (rIdx != i && (rIdx + 1 % ringCount) != i) Slash.Spawn(slashPrefab, slashProps);
        }
    }
        
    // Public Methods
    public static IEnumerator Multi(Slash slashPrefab, int count)
    {
        for (int i = 0; i < count; i += 1)
        {
            SpawnSingle(slashPrefab);
            yield return new WaitForSeconds(MULTI_DELAY);
        }
    }
    
    public static IEnumerator Single(Slash slashPrefab)
    { 
        SpawnSingle(slashPrefab);
        yield return null;
    }
}
