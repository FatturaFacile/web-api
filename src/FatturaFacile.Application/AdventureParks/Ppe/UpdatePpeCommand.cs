// <copyright file="UpdatePpeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Changes the sent fields of an item.
/// </summary>
public sealed record UpdatePpeCommand : PpeFields, ICommand<PpeDto>, ITransactionalRequest
{
    /// <summary>Gets the item.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the serial code.</summary>
    public Optional<string?> SerialCode { get; init; }
}
