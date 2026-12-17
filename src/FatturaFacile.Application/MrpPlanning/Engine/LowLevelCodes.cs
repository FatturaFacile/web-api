// <copyright file="LowLevelCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The deepest level at which each item appears in any bill of materials.</summary>
public static class LowLevelCodes
{
    /// <summary>Computes the codes; finished goods are level 0.</summary>
    /// <param name="items">The planned items.</param>
    /// <returns>The code of each item.</returns>
    /// <exception cref="BomCycleException">The bills contain a cycle.</exception>
    public static IReadOnlyDictionary<Guid, int> Compute(IReadOnlyDictionary<Guid, ItemPlanningData> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var finished = new List<Guid>();
        var state = new Dictionary<Guid, bool>();
        var path = new List<Guid>();
        foreach (var id in items.Keys)
        {
            Visit(id, items, state, path, finished);
        }

        var levels = items.Keys.ToDictionary(id => id, _ => 0);

        // Parents finish after their children, so the reverse order settles every parent first.
        for (var index = finished.Count - 1; index >= 0; index--)
        {
            var parent = finished[index];
            foreach (var child in Children(items[parent], items))
            {
                levels[child] = Math.Max(levels[child], levels[parent] + 1);
            }
        }

        return levels;
    }

    private static IEnumerable<Guid> Children(ItemPlanningData item, IReadOnlyDictionary<Guid, ItemPlanningData> items) =>
        item.Components.Select(c => c.ChildItemId).Where(items.ContainsKey).Distinct();

    private static void Visit(Guid id, IReadOnlyDictionary<Guid, ItemPlanningData> items, Dictionary<Guid, bool> state, List<Guid> path, List<Guid> finished)
    {
        if (state.TryGetValue(id, out var done))
        {
            if (!done)
            {
                var cycle = path.Skip(path.IndexOf(id)).Append(id).Select(i => items[i].Code);
                throw new BomCycleException("The bills of materials contain a cycle: " + string.Join(" > ", cycle) + ".");
            }

            return;
        }

        state[id] = false;
        path.Add(id);
        foreach (var child in Children(items[id], items))
        {
            Visit(child, items, state, path, finished);
        }

        path.RemoveAt(path.Count - 1);
        state[id] = true;
        finished.Add(id);
    }
}
