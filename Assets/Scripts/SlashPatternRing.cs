using UnityEngine;

public class SlashPatternRing : MonoBehaviour
{
    public static void Spawn(SlashProjectile slashPrefab)
    {
        int angle = 18;
        int ringCount = 360 / angle;
        int rIdx = Random.Range(0, ringCount);
        for (int i = 0; i < ringCount; i += 1)
        {
            SlashProps slashProps = new SlashProps();
            float dx = Mathf.Cos(Mathf.Deg2Rad * i * angle);
            float dy = Mathf.Sin(Mathf.Deg2Rad * i * angle);
            slashProps.Direction = new Vector2(dx, dy);
            slashProps.Speed = 2f;
            
            if (rIdx != i && (rIdx + 1 % ringCount) != i) SlashProjectile.Spawn(slashPrefab, slashProps);
        } 
    }
}
