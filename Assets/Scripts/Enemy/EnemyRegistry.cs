using System.Collections.Generic;
using UnityEngine;

public static class EnemyRegistry
{
    private static readonly List<EnemyChaser2D> Enemies = new(128);

    public static void Register(EnemyChaser2D e)
    {
        if (e == null) return;
        if (!Enemies.Contains(e)) Enemies.Add(e);
    }

    public static void Unregister(EnemyChaser2D e)
    {
        if (e == null) return;
        Enemies.Remove(e);
    }

    public static EnemyChaser2D GetClosest(Vector3 pos)
    {
        EnemyChaser2D best = null;
        var bestSqr = float.PositiveInfinity;

        for (var i = Enemies.Count - 1; i >= 0; i--)
        {
            var e = Enemies[i];
            if (e == null || !e.isActiveAndEnabled)
            {
                Enemies.RemoveAt(i);
                continue;
            }

            var sqr = (e.transform.position - pos).sqrMagnitude;
            if (!(sqr < bestSqr)) continue;
            bestSqr = sqr;
            best = e;
        }

        return best;
    }
}