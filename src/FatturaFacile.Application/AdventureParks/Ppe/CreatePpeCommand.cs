// <copyright file="CreatePpeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Registers an item.
/// </summary>
public sealed record CreatePpeCommand : PpeFields, ICommand<PpeDto>, ITransactionalRequest
{
    /// <summary>Gets the serial code.</summary>
    public Optional<string?> SerialCode { get; init; }
}
