using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public static class SlashPatternStar
{
    // Variables
    private static float SPEED = 20f;
    private static int ANGLE = 30;
    private static float DELAY = 0.5f;
    private static float MULTI_DELAY = 1.5f;
    
    // Private Methods
    private static void SpawnSingle(Slash slashPrefab, GameObject player)
    {
        int ringCount = 360 / ANGLE;
        bool flip = true;
        Vector2 dir =  player.transform.position;
        for (int i = 0; i < ringCount; i++)
        {
            if (flip)
            {
                SlashProps slashProps = new SlashProps();
                slashProps.Direction = dir;
                slashProps.Speed = SPEED;
                slashProps.Angle = ANGLE;
                slashProps.Delay = DELAY;
                Slash.Spawn(slashPrefab, slashProps);
            } 
            flip = !flip;
            dir = Vector3.RotateTowards(dir, dir.Perpendicular1(),  ANGLE * Mathf.Deg2Rad, 0f);
        }
    }
    
    // Public Methods
    public static IEnumerator Multi(Slash slashPrefab, int count)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        for (int i = 0; i < count; i++)
        {
            SpawnSingle(slashPrefab, player);
            yield return new WaitForSeconds(MULTI_DELAY);
        }
    }
    
    public static IEnumerator Single(Slash slashPrefab)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        SpawnSingle(slashPrefab, player);
        yield return null;
    }
}
