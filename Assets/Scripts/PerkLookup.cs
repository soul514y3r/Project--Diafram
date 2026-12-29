using UnityEngine;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

[NoAutoStaticsCleanup]
public static class PerkLookup
{
    static readonly Dictionary<string, int> indexById = new();

    public static void Build(PerkDefinition[] perks)
    {
        indexById.Clear();
        for (int i = 0; i < perks.Length; i++)
            indexById.Add(perks[i].displayName, i); // throws on a duplicate ID
    }

    public static bool TryGetIndex(string id, out int index) =>
        indexById.TryGetValue(id, out index);
}