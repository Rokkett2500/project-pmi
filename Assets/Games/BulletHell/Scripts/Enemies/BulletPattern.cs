using System.Collections.Generic;
using UnityEngine;

namespace BulletHell.Enemies
{
    public static class BulletPattern
    {
        // Builds a list of direction vectors spread evenly around a full circle.
        // EnemyController uses it to fire a ring of bullets.
        public static List<Vector2> GetRingPattern(int count, float offsetAngle = 0f)
        {
            List<Vector2> dirs = new List<Vector2>();
            float angleStep = 360f / count;
            for (int i = 0; i < count; i++)
            {
                float angle = (i * angleStep + offsetAngle) * Mathf.Deg2Rad;
                dirs.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
            }
            return dirs;
        }

        // Builds directions spread across an arc, starting at baseAngle.
        // Used for the aimed spread shot and for the continuous spiral.
        public static List<Vector2> GetSpiralPattern(int count, float baseAngle, float spread)
        {
            List<Vector2> dirs = new List<Vector2>();
            float angleStep = spread / Mathf.Max(1, count - 1);
            for (int i = 0; i < count; i++)
            {
                float angle = (baseAngle + (i * angleStep)) * Mathf.Rad2Deg;
                dirs.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
            }
            return dirs;
        }
    }
}
