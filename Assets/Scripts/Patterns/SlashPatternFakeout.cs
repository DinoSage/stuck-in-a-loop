using System.Collections;
using UnityEngine;

public static class SlashPatternFakeout
{
    private static float SPEED = 3f;
    private static float SCALE = 2f;
    private static float OFFSET_DEG = 30f;
    
    public static IEnumerator Attack(SlashProjectile slashPrefab)
    {
        GameObject player = GameObject.FindWithTag("Player");
        Vector3 playerPos = player.transform.position;
        Vector2 rightPerp = new Vector2(-playerPos.y, playerPos.x);
        Vector2 leftPerp = new Vector2(playerPos.y, -playerPos.x);
        
        SlashProps props1 = new SlashProps();
        props1.Direction = Vector3.RotateTowards(playerPos, rightPerp, OFFSET_DEG * Mathf.Deg2Rad, 0f);
        props1.Position =  props1.Direction.normalized;
        props1.Speed = SPEED;
        props1.ScaleX = SCALE;
        props1.ScaleY = SCALE;
        SlashProjectile.Spawn(slashPrefab, props1);
        
        SlashProps props2 = new SlashProps();
        props2.Direction = Vector3.RotateTowards(playerPos, leftPerp,  OFFSET_DEG * Mathf.Deg2Rad, 0f);
        props2.Position =  props2.Direction.normalized;
        props2.Speed = SPEED;
        props2.ScaleX = SCALE;
        props2.ScaleY = SCALE;
        SlashProjectile.Spawn(slashPrefab, props2);
        
        yield return null;
    }
}
