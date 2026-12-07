// <copyright file="ConsolidationAccountMappingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A group account mapping as the API returns it (Laravel "ConsolidationInputResource" of a "ConsolidationAccountMapping").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="GroupId">The group.</param>
/// <param name="MemberTenantId">The tenant of the member.</param>
/// <param name="AccountId">The account of the member.</param>
/// <param name="GroupAccountCode">The code of the group account.</param>
/// <param name="GroupAccountName">The name of the group account.</param>
public sealed record ConsolidationAccountMappingDto(Guid Id, Guid GroupId, Guid MemberTenantId, Guid AccountId, string GroupAccountCode, string? GroupAccountName)
{
    /// <summary>
    /// Builds the DTO of a mapping.
    /// </summary>
    /// <param name="mapping">The mapping.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationAccountMappingDto From(ConsolidationAccountMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        return new ConsolidationAccountMappingDto(mapping.Id, mapping.GroupId, mapping.MemberTenantId, mapping.AccountId, mapping.GroupAccountCode, mapping.GroupAccountName);
    }
}
