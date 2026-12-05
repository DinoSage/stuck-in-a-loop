using System.Collections;
using UnityEngine;

public static class SlashPatternGiant
{
    
    public static IEnumerator Attack(SlashProjectile slashPrefab)
    {
        GameObject player = GameObject.FindWithTag("Player");
        SlashProps props = new SlashProps();
        props.Direction = player.transform.position;
        props.Position =  props.Direction.normalized;
        props.Speed = 3f;
        props.ScaleX = 3f;
        props.ScaleY = 3f;
        SlashProjectile.Spawn(slashPrefab, props);
        yield return null;
    }
}
