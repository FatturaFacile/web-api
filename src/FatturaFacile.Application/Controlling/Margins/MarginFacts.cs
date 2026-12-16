// <copyright file="MarginFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Narrows and groups sales margin facts by the columns of the reports.</summary>
public static class MarginFacts
{
    /// <summary>Gives the key of a fact in a column.</summary>
    /// <param name="fact">The fact.</param>
    /// <param name="column">The column.</param>
    /// <returns>The key, empty when unassigned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The column is unknown.</exception>
    public static string Key(SalesMarginFact fact, string column)
    {
        ArgumentNullException.ThrowIfNull(fact);
        return column switch
        {
            "product_id" => Text(fact.ProductId),
            "product_family_id" => Text(fact.ProductFamilyId),
            "customer_id" => Text(fact.CustomerId),
            "country_code" => fact.CountryCode ?? string.Empty,
            "region_code" => fact.RegionCode ?? string.Empty,
            "province_code" => fact.ProvinceCode ?? string.Empty,
            "sales_agent_id" => Text(fact.SalesAgentId),
            "production_department_id" => Text(fact.ProductionDepartmentId),
            "cost_center_id" => Text(fact.CostCenterId),
            "job_id" => Text(fact.JobId),
            _ => throw new ArgumentOutOfRangeException(nameof(column), column, "Unknown column."),
        };
    }

    /// <summary>Tells whether a fact passes the filters.</summary>
    /// <param name="fact">The fact.</param>
    /// <param name="filters">The values by column name.</param>
    /// <param name="centers">The cost center filtered on and its descendants.</param>
    /// <returns>True when the fact passes.</returns>
    public static bool Matches(SalesMarginFact fact, IReadOnlyDictionary<string, string> filters, IReadOnlySet<string> centers)
    {
        ArgumentNullException.ThrowIfNull(fact);
        ArgumentNullException.ThrowIfNull(filters);
        ArgumentNullException.ThrowIfNull(centers);
        return filters.All(filter => string.Equals(filter.Key, "cost_center_id", StringComparison.Ordinal)
            ? centers.Contains(Key(fact, filter.Key))
            : string.Equals(Key(fact, filter.Key), filter.Value, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Gives a cost center and all its descendants.</summary>
    /// <param name="centers">The cost centers.</param>
    /// <param name="root">The center.</param>
    /// <returns>The keys.</returns>
    public static IReadOnlySet<string> Subtree(IReadOnlyCollection<ControllingCostCenter> centers, Guid root)
    {
        ArgumentNullException.ThrowIfNull(centers);
        var found = new HashSet<Guid> { root };
        var children = centers.Where(c => c.ParentId is not null).ToLookup(c => c.ParentId!.Value);
        var pending = new Queue<Guid>([root]);
        while (pending.TryDequeue(out var parent))
        {
            foreach (var child in children[parent].Where(c => found.Add(c.Id)))
            {
                pending.Enqueue(child.Id);
            }
        }

        return found.Select(id => id.ToString("D", CultureInfo.InvariantCulture)).ToHashSet(StringComparer.Ordinal);
    }

    private static string Text(Guid? id) => id?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty;
}
