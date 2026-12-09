// <copyright file="HarnessSizeAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Fills the harness sizes booked on a ticket with its visitors: everybody gets the size recommended for them when the ticket holds
/// one, the others take the closest size that is left on the booking, and a visitor for whom nothing is left keeps the
/// recommended size.
/// </summary>
public static class HarnessSizeAllocator
{
    /// <summary>Allocates the sizes.</summary>
    /// <param name="recommended">The size recommended for each visitor.</param>
    /// <param name="booked">The harnesses held by the ticket.</param>
    /// <returns>The size of each visitor, in the order of <paramref name="recommended"/>.</returns>
    public static IReadOnlyList<string> Allocate(IReadOnlyList<string> recommended, IEnumerable<(string Size, int Quantity)> booked)
    {
        ArgumentNullException.ThrowIfNull(recommended);
        ArgumentNullException.ThrowIfNull(booked);
        var order = AdventureParksDefaults.BookableSizes.ToList();
        var left = new List<KeyValuePair<string, int>>();
        foreach (var (size, quantity) in booked.OrderBy(b => order.IndexOf(b.Size)))
        {
            var index = left.FindIndex(l => string.Equals(l.Key, size, StringComparison.Ordinal));
            if (index < 0)
            {
                left.Add(new KeyValuePair<string, int>(size, quantity));
            }
            else
            {
                left[index] = new KeyValuePair<string, int>(size, left[index].Value + quantity);
            }
        }

        var result = new string?[recommended.Count];
        for (var i = 0; i < recommended.Count; i++)
        {
            var index = left.FindIndex(l => l.Value > 0 && string.Equals(l.Key, recommended[i], StringComparison.Ordinal));
            if (index >= 0)
            {
                left[index] = new KeyValuePair<string, int>(left[index].Key, left[index].Value - 1);
                result[i] = recommended[i];
            }
        }

        for (var i = 0; i < recommended.Count; i++)
        {
            if (result[i] is not null)
            {
                continue;
            }

            var wanted = Math.Max(0, order.IndexOf(recommended[i]));
            var best = -1;
            var bestDistance = int.MaxValue;
            for (var candidate = 0; candidate < left.Count; candidate++)
            {
                var distance = Math.Abs(Math.Max(0, order.IndexOf(left[candidate].Key)) - wanted);
                if (left[candidate].Value > 0 && distance < bestDistance)
                {
                    best = candidate;
                    bestDistance = distance;
                }
            }

            if (best < 0)
            {
                result[i] = recommended[i];
                continue;
            }

            left[best] = new KeyValuePair<string, int>(left[best].Key, left[best].Value - 1);
            result[i] = left[best].Key;
        }

        return [.. result.Select(size => size!)];
    }
}
