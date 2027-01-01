// <copyright file="SaveCrmTerritoryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Creates or changes a territory.</summary>
public sealed record SaveCrmTerritoryCommand : ICommand<CrmTerritoryDto>
{
    /// <summary>Gets the territory, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerUserId { get; init; }

    /// <summary>Gets the criteria.</summary>
    public Optional<CrmTerritoryCriteria?> Criteria { get; init; }

    /// <summary>Gets the priority.</summary>
    public int? Priority { get; init; }

    /// <summary>Gets a value indicating whether accounts are assigned to it.</summary>
    public bool? IsActive { get; init; }
}
