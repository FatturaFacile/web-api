// <copyright file="CrmTerritoryAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>The membership of an account in a territory.</summary>
/// <param name="AccountId">The account.</param>
/// <param name="TerritoryId">The territory.</param>
/// <param name="Source">"manual" or "rule".</param>
/// <param name="AssignedAt">When it was assigned.</param>
/// <param name="Account">The name of the account.</param>
public sealed record CrmTerritoryAccountDto(Guid AccountId, Guid? TerritoryId, string? Source, DateTime? AssignedAt, CrmTerritoryAccountRefDto Account)
{
    /// <summary>Builds the answer of an account.</summary>
    /// <param name="account">The account.</param>
    /// <returns>The answer.</returns>
    public static CrmTerritoryAccountDto From(Domain.Crm.CrmAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        return new CrmTerritoryAccountDto(
            account.Id,
            account.TerritoryId,
            account.TerritorySource,
            account.TerritoryAssignedAt,
            new CrmTerritoryAccountRefDto(account.Id, account.Name, account.AccountNumber, account.Industry, account.Tier));
    }
}
