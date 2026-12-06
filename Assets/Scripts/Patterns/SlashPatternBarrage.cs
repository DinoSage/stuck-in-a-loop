using System.Collections;
using UnityEngine;

public static class SlashPatternBarrage
{
    // Variables
    private static float SCALE = 3f;
    private static float SPEED = 5f;

    // Private Methods
    private static void SpawnSingle(SlashProjectile slashPrefab, GameObject player)
    {
        SlashProps props = new SlashProps();
        props.Direction = player.transform.position;
        props.Position =  props.Direction.normalized;
        props.Speed = SPEED;
        props.ScaleX = SCALE;
        props.ScaleY = SCALE;
        SlashProjectile.Spawn(slashPrefab, props);
    }
    
    // Public Methods
    public static IEnumerator Multi(SlashProjectile slashPrefab, int count, float delay)
    {
        GameObject player = GameObject.FindWithTag("Player");
        for (int i = 0; i < count; i++)
        {
            SpawnSingle(slashPrefab, player);
            yield return new WaitForSeconds(delay);
        }
    }

    public static IEnumerator Single(SlashProjectile slashPrefab)
    {
        GameObject player = GameObject.FindWithTag("Player");
        SpawnSingle(slashPrefab, player);
        yield return null;
    }
}
