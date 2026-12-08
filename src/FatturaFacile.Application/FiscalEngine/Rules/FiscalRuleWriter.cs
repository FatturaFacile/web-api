// <copyright file="FiscalRuleWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// The write rules of the company rows: statutory rows are read-only and the periods of one country, kind and code must not
/// overlap inside the company (Laravel "FiscalRuleService" and "FiscalRulePolicy").
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class FiscalRuleWriter(IRepository<FiscalRule> rules, ITenantProvider tenantProvider)
{
    /// <summary>Gets a rule the company may change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    /// <exception cref="EntityNotFoundException">The rule is not visible.</exception>
    /// <exception cref="ForbiddenAccessException">The rule is a statutory one.</exception>
    public async Task<FiscalRule> RequireOwnAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalRule), id);
        return rule.TenantId is not null && rule.TenantId == tenantProvider.TenantId
            ? rule
            : throw new ForbiddenAccessException(FiscalEngineErrors.GlobalRuleReadOnly, "Statutory fiscal rules are read-only.");
    }

    /// <summary>Refuses an active period that overlaps another active rule of the company.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="ruleType">The kind of rule.</param>
    /// <param name="code">The code.</param>
    /// <param name="validFrom">The first day.</param>
    /// <param name="validTo">The last day.</param>
    /// <param name="ignoreId">The rule being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the period is free.</returns>
    /// <exception cref="ConflictException">The period overlaps another rule.</exception>
    public async Task EnsureNoOverlapAsync(string country, string ruleType, string code, DateOnly validFrom, DateOnly? validTo, Guid? ignoreId, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId;
        var same = await rules.ListAsync(
            r => r.TenantId == tenantId && r.Country == country && r.RuleType == ruleType && r.Code == code,
            cancellationToken).ConfigureAwait(false);
        if (same.Any(r => r.IsActive && r.Id != ignoreId && Overlaps(r, validFrom, validTo)))
        {
            throw new ConflictException(
                FiscalEngineErrors.RulePeriodOverlap,
                $"A {ruleType} rule {code} for {country} already covers part of this period.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { [nameof(country)] = country, ["type"] = ruleType, [nameof(code)] = code });
        }
    }

    private static bool Overlaps(FiscalRule rule, DateOnly validFrom, DateOnly? validTo) =>
        (rule.ValidTo is null || rule.ValidTo >= validFrom) && (validTo is null || rule.ValidFrom <= validTo);
}
