// <copyright file="BulkQualityRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Loads the quality rules of the tenant.</summary>
/// <param name="rules">The saved rules.</param>
public sealed class BulkQualityRules(IRepository<BulkDataQualityRule> rules)
{
    /// <summary>Gets the effective rules of an entity.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    public Task<BulkQualityRuleSet> ForAsync(BulkEntityDefinition entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return ForCoreAsync(entity, cancellationToken);
    }

    private static JsonElement? Parse(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);

    private async Task<BulkQualityRuleSet> ForCoreAsync(BulkEntityDefinition entity, CancellationToken cancellationToken)
    {
        var key = entity.Key;
        var saved = await rules.ListAsync(r => r.EntityType == key, cancellationToken).ConfigureAwait(false);
        return BulkQualityRuleSet.For(
            entity,
            saved.ToDictionary(r => (r.RuleType, r.RuleCode), r => new BulkRuleSetting(r.IsEnabled, r.Severity, Parse(r.ConfigJson))));
    }
}
