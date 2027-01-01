// <copyright file="CrmTerritoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>A sales territory.</summary>
/// <param name="Id">The id.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="OwnerUserId">The owner.</param>
/// <param name="Criteria">The criteria.</param>
/// <param name="Priority">The priority, lowest first.</param>
/// <param name="IsActive">Whether accounts are assigned to it.</param>
public sealed record CrmTerritoryDto(Guid Id, string Code, string Name, Guid? OwnerUserId, CrmTerritoryCriteria Criteria, int Priority, bool IsActive)
{
    /// <summary>Builds the answer of a territory.</summary>
    /// <param name="territory">The territory.</param>
    /// <returns>The answer.</returns>
    public static CrmTerritoryDto From(CrmSalesTerritory territory)
    {
        ArgumentNullException.ThrowIfNull(territory);
        return new CrmTerritoryDto(
            territory.Id,
            territory.Code,
            territory.Name,
            territory.OwnerUserId,
            CrmTerritoryRules.Read(territory.Criteria),
            territory.Priority,
            territory.IsActive);
    }
}
