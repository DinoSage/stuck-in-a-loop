using System.Collections;
using UnityEngine;

public static class SlashPatternGiant
{
    private static float SCALE = 3f;
    private static float SPEED = 3f;
    
    public static IEnumerator Attack(SlashProjectile slashPrefab)
    {
        GameObject player = GameObject.FindWithTag("Player");
        SlashProps props = new SlashProps();
        props.Direction = player.transform.position;
        props.Position =  props.Direction.normalized;
        props.Speed = SPEED;
        props.ScaleX = SCALE;
        props.ScaleY = SCALE;
        SlashProjectile.Spawn(slashPrefab, props);
        yield return null;
    }
}
