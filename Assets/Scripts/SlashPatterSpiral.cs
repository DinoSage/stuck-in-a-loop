using System.Collections;
using UnityEngine;

public static class SlashPatternSpiral
{
    private static float SPEED = 2f;
    private static int ANGLE_DEG = 18;
    
    public static IEnumerator Attack(SlashProjectile slashPrefab, float delay)
    {
        int angle = 18;
        int ringCount = 720 / angle;
        for (int i = 0; i < ringCount; i++)
        {
            SlashProps slashProps = new SlashProps();
            float dx = Mathf.Cos(Mathf.Deg2Rad * i * angle);
            float dy = Mathf.Sin(Mathf.Deg2Rad * i * angle);
            slashProps.Direction = new Vector2(dx, dy);
            slashProps.Position = new Vector2(dx, dy);
            slashProps.Speed = 2f;
            SlashProjectile.Spawn(slashPrefab, slashProps);
            yield return new WaitForSeconds(delay);
        }
    }
    
}
