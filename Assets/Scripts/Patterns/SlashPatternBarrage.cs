using System.Collections;
using UnityEngine;

public static class SlashPatternBarrage
{
    // Variables
    private static float ANGLE = 30f;
    private static float SPEED = 20f;
    private static float DELAY = 0.5f;
    private static float MULTI_DELAY = 0.6f;

    // Private Methods
    private static void SpawnSingle(Slash slashPrefab, GameObject player)
    {
        SlashProps props = new SlashProps();
        props.Direction = player.transform.position;
        props.Position =  props.Direction.normalized;
        props.Speed = SPEED;
        props.Angle = ANGLE;
        props.Delay = DELAY;
        Slash.Spawn(slashPrefab, props);
    }
    
    // Public Methods
    public static IEnumerator Multi(Slash slashPrefab, int count)
    {
        GameObject player = GameObject.FindWithTag("Player");
        for (int i = 0; i < count; i++)
        {
            SpawnSingle(slashPrefab, player);
            yield return new WaitForSeconds(MULTI_DELAY);
        }
    }

    public static IEnumerator Single(Slash slashPrefab)
    {
        GameObject player = GameObject.FindWithTag("Player");
        SpawnSingle(slashPrefab, player);
        yield return null;
    }
}
