// <copyright file="IntercompanyMappingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An intercompany account mapping as the API returns it (Laravel "IntercompanyRelationResource" mappings).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="MappingType">The type: receivable_payable, revenue_cost or investment_equity.</param>
/// <param name="AccountAId">The account of the first company.</param>
/// <param name="AccountBId">The account of the second company, if any.</param>
public sealed record IntercompanyMappingDto(Guid Id, string MappingType, Guid AccountAId, Guid? AccountBId)
{
    /// <summary>
    /// Builds the DTO of a mapping.
    /// </summary>
    /// <param name="mapping">The mapping.</param>
    /// <returns>The DTO.</returns>
    public static IntercompanyMappingDto From(IntercompanyAccountMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        return new IntercompanyMappingDto(mapping.Id, mapping.MappingType, mapping.AccountAId, mapping.AccountBId);
    }
}
