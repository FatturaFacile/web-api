// <copyright file="AccountMappingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>One role to map, as sent.</summary>
public sealed record AccountMappingInput
{
    /// <summary>Gets the posting role.</summary>
    public Optional<string?> Role { get; init; }

    /// <summary>Gets the ledger account.</summary>
    public Optional<Guid?> AccountId { get; init; }
}
