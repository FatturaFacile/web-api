// <copyright file="SetCrmAccountTerritoryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Places an account in a territory by hand, or takes it out.</summary>
public sealed record SetCrmAccountTerritoryCommand : ICommand<CrmTerritoryAccountDto>
{
    /// <summary>Gets the account.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the territory, or null to remove the account from its territory.</summary>
    public Guid? TerritoryId { get; init; }
}
