using System.Collections;
using UnityEngine;

public static class SlashPatternBarrage
{
    // Variables
    private static float SCALE = 1f; // temp, was 3f
    private static float SPEED = 5f;

    // Private Methods
    private static void SpawnSingle(Slash slashPrefab, GameObject player)
    {
        SlashProps props = new SlashProps();
        props.Direction = player.transform.position;
        props.Position =  props.Direction.normalized;
        props.Speed = SPEED;
        props.ScaleX = SCALE;
        props.ScaleY = SCALE;
        Slash.Spawn(slashPrefab, props);
    }
    
    // Public Methods
    public static IEnumerator Multi(Slash slashPrefab, int count, float delay)
    {
        GameObject player = GameObject.FindWithTag("Player");
        for (int i = 0; i < count; i++)
        {
            SpawnSingle(slashPrefab, player);
            yield return new WaitForSeconds(delay);
        }
    }

    public static IEnumerator Single(Slash slashPrefab)
    {
        GameObject player = GameObject.FindWithTag("Player");
        SpawnSingle(slashPrefab, player);
        yield return null;
    }
}
