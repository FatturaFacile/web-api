// <copyright file="IntercompanyRelationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An intercompany relation as the API returns it (Laravel "IntercompanyRelationResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="GroupId">The group.</param>
/// <param name="EntityATenantId">The tenant of the first company.</param>
/// <param name="EntityBTenantId">The tenant of the second company.</param>
/// <param name="ToleranceAmount">The tolerance with four decimals.</param>
/// <param name="Currency">The currency the balances are compared in, if fixed.</param>
/// <param name="Description">The description.</param>
/// <param name="Mappings">The account mappings, when they are loaded.</param>
public sealed record IntercompanyRelationDto(
    Guid Id,
    Guid GroupId,
    Guid EntityATenantId,
    Guid EntityBTenantId,
    string ToleranceAmount,
    string? Currency,
    string? Description,
    IReadOnlyList<IntercompanyMappingDto>? Mappings)
{
    /// <summary>
    /// Builds the DTO of a relation.
    /// </summary>
    /// <param name="relation">The relation.</param>
    /// <param name="mappings">The account mappings, or <see langword="null"/> when they are not loaded.</param>
    /// <returns>The DTO.</returns>
    public static IntercompanyRelationDto From(IntercompanyRelation relation, IReadOnlyList<IntercompanyAccountMapping>? mappings)
    {
        ArgumentNullException.ThrowIfNull(relation);
        return new IntercompanyRelationDto(
            relation.Id,
            relation.GroupId,
            relation.EntityATenantId,
            relation.EntityBTenantId,
            AccrualAmounts.Text4(relation.ToleranceAmount),
            relation.Currency,
            relation.Description,
            mappings is null ? null : [.. mappings.Select(IntercompanyMappingDto.From)]);
    }
}
