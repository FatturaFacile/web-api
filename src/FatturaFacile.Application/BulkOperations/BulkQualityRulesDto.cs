// <copyright file="BulkQualityRulesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The quality rules of an entity.</summary>
/// <param name="Rules">The rules.</param>
public sealed record BulkQualityRulesDto(IReadOnlyList<BulkQualityRuleDto> Rules)
{
    /// <summary>Lists the rules of a rule set.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="set">The rules.</param>
    /// <returns>The list of rules.</returns>
    public static BulkQualityRulesDto From(string entity, BulkQualityRuleSet set)
    {
        ArgumentNullException.ThrowIfNull(set);
        return new([.. set.All.Select(r => new BulkQualityRuleDto(entity, r.Key.Type, r.Key.Code, r.Setting.Enabled, r.Setting.Severity, r.Setting.Config))]);
    }
}
